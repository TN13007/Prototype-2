#!/usr/bin/env python3
"""Run repository validators and the Godot/.NET verification pipeline."""

from __future__ import annotations

import argparse
import re
import subprocess
import sys
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[1]

SNAKE_CASE = re.compile(r"^[a-z][a-z0-9]*(?:_[a-z0-9]+)*$")
PASCAL_CASE = re.compile(r"^[A-Z][A-Za-z0-9]*$")
BRANCH_NAME = re.compile(
    r"^(feat|fix|docs|test|refactor|chore)/[1-9][0-9]*-[a-z0-9]+(?:-[a-z0-9]+)*$"
)
CSHARP_TYPE = re.compile(r"\b(?:class|record|struct)\s+([A-Za-z_][A-Za-z0-9_]*)")
RESOURCE_SECTION = re.compile(r'^\[(ext_resource|sub_resource)\s+(.*?)\]$')
NODE_SECTION = re.compile(r'^\[node\s+(.*?)\]$')
SCENE_HEADER = re.compile(r'^\[gd_scene\s+.*\bformat=3(?:\s|\])')
ATTRIBUTE = re.compile(r'([A-Za-z_][A-Za-z0-9_]*)="([^"]*)"')
RESOURCE_REFERENCE = re.compile(r'\b(ExtResource|SubResource)\("([^"]+)"\)')
MARKDOWN_LINK = re.compile(r'!?\[[^\]]*\]\((<[^>]+>|[^)\s]+)(?:\s+[^)]*)?\)')
MARKDOWN_HEADING = re.compile(r"^#{1,6}\s+(.+?)\s*#*\s*$")
CODE_FENCE = re.compile(r"^\s*(\x60{3,}|~{3,})")


def get_changed_paths(base: str, head: str, root: Path = ROOT) -> list[str]:
    result = subprocess.run(
        ["git", "diff", "--name-only", "--diff-filter=ACMR", f"{base}...{head}"],
        cwd=root,
        text=True,
        capture_output=True,
        check=True,
    )
    return sorted({path for path in result.stdout.splitlines() if path})


def validate_branch_name(branch: str) -> list[str]:
    if BRANCH_NAME.fullmatch(branch):
        return []

    return [
        f"Invalid branch '{branch}'. Expected "
        "'<type>/<issue-number>-<kebab-case-description>'."
    ]


def validate_changed_paths(paths: list[str]) -> list[str]:
    issues: list[str] = []

    for path in paths:
        parts = Path(path).parts
        if not parts:
            continue

        if parts[0] in {"scenes", "resources", "assets"}:
            for directory in parts[1:-1]:
                if not SNAKE_CASE.fullmatch(directory):
                    issues.append(
                        f"{path}: directory '{directory}' must use lowercase snake_case."
                    )

            resource_extensions = {
                ".tscn", ".tres", ".png", ".webp", ".jpg", ".jpeg",
                ".ogg", ".wav", ".mp3", ".ttf", ".otf",
            }
            if Path(path).suffix.lower() in resource_extensions:
                if not SNAKE_CASE.fullmatch(Path(path).stem):
                    issues.append(
                        f"{path}: authored resource filename must use lowercase snake_case."
                    )

        if parts[0] in {"scripts", "tests"}:
            for directory in parts[1:-1]:
                if not SNAKE_CASE.fullmatch(directory):
                    issues.append(
                        f"{path}: directory '{directory}' must use lowercase snake_case."
                    )

        if parts[0] == "tools":
            for directory in parts[1:-1]:
                if not SNAKE_CASE.fullmatch(directory):
                    issues.append(
                        f"{path}: tool directory '{directory}' must use lowercase snake_case."
                    )

            if Path(path).suffix == ".py":
                if not SNAKE_CASE.fullmatch(Path(path).stem):
                    issues.append(
                        f"{path}: Python tool filename must use lowercase snake_case."
                    )

        if Path(path).suffix == ".cs" and not PASCAL_CASE.fullmatch(Path(path).stem):
            issues.append(f"{path}: C# source filename must use PascalCase.")

    return issues


def validate_csharp_files(root: Path = ROOT) -> list[str]:
    issues: list[str] = []
    excluded_directories = {".git", ".godot", "bin", "obj"}

    for source_path in sorted(root.rglob("*.cs")):
        relative_parts = source_path.relative_to(root).parts
        if excluded_directories.intersection(relative_parts):
            continue

        if not PASCAL_CASE.fullmatch(source_path.stem):
            issues.append(
                f"{source_path.relative_to(root)}: C# source filename must use PascalCase."
            )
            continue

        try:
            source = source_path.read_text(encoding="utf-8")
        except (OSError, UnicodeError) as error:
            issues.append(
                f"{source_path.relative_to(root)}: cannot read C# source: {error}"
            )
            continue

        type_match = CSHARP_TYPE.search(source)
        if type_match and type_match.group(1) != source_path.stem:
            issues.append(
                f"{source_path.relative_to(root)}: primary type '{type_match.group(1)}' "
                f"must match filename '{source_path.stem}.cs'."
            )

    return issues


def find_exact_case_file(root: Path, relative_path: str) -> Path | None:
    current_path = root

    for part in Path(relative_path).parts:
        if not current_path.is_dir():
            return None

        try:
            exact_names = {entry.name for entry in current_path.iterdir()}
        except OSError:
            return None

        if part not in exact_names:
            return None

        current_path = current_path / part

    return current_path if current_path.is_file() else None


def validate_scene_file(scene_path: Path, root: Path = ROOT) -> list[str]:
    try:
        lines = scene_path.read_text(encoding="utf-8").splitlines()
    except (OSError, UnicodeError) as error:
        return [f"{scene_path}: cannot read scene: {error}"]

    issues: list[str] = []
    resource_ids = {
        "ext_resource": set(),
        "sub_resource": set(),
    }
    nodes: list[tuple[int, str, str]] = []
    header_count = 0

    for line_number, raw_line in enumerate(lines, start=1):
        line = raw_line.strip()
        if not line or line.startswith(";"):
            continue

        if line.startswith("[gd_scene"):
            header_count += 1
            if header_count > 1 or not SCENE_HEADER.match(line):
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: invalid Godot 4 scene header."
                )
            continue

        resource_match = RESOURCE_SECTION.fullmatch(line)
        if resource_match:
            section_name, raw_attributes = resource_match.groups()
            attributes = dict(ATTRIBUTE.findall(raw_attributes))
            resource_id = attributes.get("id")

            if not resource_id:
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: resource declaration has no id."
                )
            elif resource_id in resource_ids[section_name]:
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: duplicate resource id '{resource_id}'."
                )
            else:
                resource_ids[section_name].add(resource_id)

            resource_path = attributes.get("path", "")
            if resource_path.startswith("res://"):
                relative_resource_path = resource_path.removeprefix("res://")
                if find_exact_case_file(root, relative_resource_path) is None:
                    issues.append(
                        f"{scene_path.relative_to(root)}:{line_number}: missing resource "
                        f"or wrong path casing: {resource_path}."
                    )
            continue

        node_match = NODE_SECTION.fullmatch(line)
        if node_match:
            raw_attributes = node_match.group(1)
            attributes = dict(ATTRIBUTE.findall(raw_attributes))
            node_name = attributes.get("name", "")
            parent_path = attributes.get("parent", "")

            if not node_name:
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: node has no name."
                )
                continue

            if not PASCAL_CASE.fullmatch(node_name):
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: "
                    f"node name '{node_name}' must use PascalCase."
                )

            is_scene_instance = "instance=" in raw_attributes
            if not attributes.get("type") and not is_scene_instance:
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: node has no type or instance."
                )

            nodes.append((line_number, node_name, parent_path))
            continue

        if line.startswith("["):
            issues.append(
                f"{scene_path.relative_to(root)}:{line_number}: unsupported or malformed section."
            )

    if header_count != 1:
        issues.append(
            f"{scene_path.relative_to(root)}: expected exactly one [gd_scene format=3] header."
        )

    root_nodes = [node for node in nodes if not node[2]]
    if len(root_nodes) != 1:
        issues.append(
            f"{scene_path.relative_to(root)}: expected exactly one root node, "
            f"found {len(root_nodes)}."
        )

    node_paths: set[str] = set()
    for _, node_name, parent_path in nodes:
        node_path = (
            node_name
            if not parent_path or parent_path == "."
            else f"{parent_path}/{node_name}"
        )
        if node_path in node_paths:
            issues.append(
                f"{scene_path.relative_to(root)}: duplicate node path '{node_path}'."
            )
        node_paths.add(node_path)

    for line_number, _, parent_path in nodes:
        if parent_path and parent_path != "." and parent_path not in node_paths:
            issues.append(
                f"{scene_path.relative_to(root)}:{line_number}: "
                f"parent path '{parent_path}' does not exist."
            )

    for line_number, raw_line in enumerate(lines, start=1):
        code = raw_line.split(";", 1)[0]
        for resource_kind, resource_id in RESOURCE_REFERENCE.findall(code):
            section_name = (
                "ext_resource" if resource_kind == "ExtResource" else "sub_resource"
            )
            if resource_id not in resource_ids[section_name]:
                issues.append(
                    f"{scene_path.relative_to(root)}:{line_number}: "
                    f"{resource_kind} references unknown id '{resource_id}'."
                )

    return issues


def validate_scenes(root: Path = ROOT) -> list[str]:
    excluded_directories = {".git", ".godot", "bin", "obj"}
    scene_paths = [
        path
        for path in root.rglob("*.tscn")
        if not excluded_directories.intersection(path.relative_to(root).parts)
    ]

    return [
        issue
        for scene_path in sorted(scene_paths)
        for issue in validate_scene_file(scene_path, root)
    ]


def remove_code_fences(content: str) -> list[str]:
    visible_lines: list[str] = []
    active_marker = ""
    active_marker_length = 0

    for line in content.splitlines():
        fence_match = CODE_FENCE.match(line)
        if fence_match:
            marker = fence_match.group(1)
            if not active_marker:
                active_marker = marker[0]
                active_marker_length = len(marker)
            elif marker[0] == active_marker and len(marker) >= active_marker_length:
                active_marker = ""
                active_marker_length = 0
            continue

        if not active_marker:
            visible_lines.append(line)

    return visible_lines


def markdown_slug(heading: str) -> str:
    heading = re.sub(r"\x60([^\x60]+)\x60", r"\1", heading)
    heading = re.sub(r"!\[([^\]]+)\]\([^)]*\)", r"\1", heading)
    heading = heading.replace("*", "").replace("_", "").lower()
    heading = re.sub(r"[^\w\- ]", "", heading, flags=re.UNICODE)
    return re.sub(r"\s+", "-", heading).strip("-")


def get_markdown_anchors(content: str) -> set[str]:
    anchors: set[str] = set()
    heading_counts: dict[str, int] = {}

    for line in remove_code_fences(content):
        heading_match = MARKDOWN_HEADING.match(line)
        if not heading_match:
            continue

        base_slug = markdown_slug(heading_match.group(1))
        occurrence = heading_counts.get(base_slug, 0)
        heading_counts[base_slug] = occurrence + 1
        anchors.add(
            base_slug if occurrence == 0 else f"{base_slug}-{occurrence}"
        )

    return anchors


def get_markdown_files(root: Path = ROOT) -> list[Path]:
    result = subprocess.run(
        [
            "git",
            "ls-files",
            "--cached",
            "--others",
            "--exclude-standard",
        ],
        cwd=root,
        text=True,
        capture_output=True,
        check=True,
    )

    return sorted(
        root / path
        for path in set(result.stdout.splitlines())
        if path.lower().endswith(".md")
    )


def validate_markdown_links(root: Path = ROOT) -> list[str]:
    markdown_files = get_markdown_files(root)
    issues: list[str] = []

    for source_path in markdown_files:
        if not source_path.is_file():
            continue

        relative_source = source_path.relative_to(root).as_posix()
        visible_lines = remove_code_fences(
            source_path.read_text(encoding="utf-8")
        )

        for line_number, raw_line in enumerate(visible_lines, start=1):
            line_without_inline_code = re.sub(
                r"\x60+[^\x60]*\x60+",
                "",
                raw_line,
            )

            for link_match in MARKDOWN_LINK.finditer(line_without_inline_code):
                target = link_match.group(1).strip("<>")
                parsed_target = urlsplit(target)

                if parsed_target.scheme or parsed_target.netloc:
                    continue

                relative_target = unquote(parsed_target.path)
                destination = (
                    (source_path.parent / relative_target).resolve()
                    if relative_target
                    else source_path.resolve()
                )

                try:
                    destination.relative_to(root.resolve())
                except ValueError:
                    issues.append(
                        f"{relative_source}:{line_number}: "
                        f"link escapes repository: {target}"
                    )
                    continue

                if destination.is_dir():
                    continue

                if not destination.is_file():
                    issues.append(
                        f"{relative_source}:{line_number}: "
                        f"missing relative link target: {target}"
                    )
                    continue

                if parsed_target.fragment and destination.suffix.lower() == ".md":
                    target_content = destination.read_text(encoding="utf-8")
                    target_anchors = get_markdown_anchors(target_content)
                    if unquote(parsed_target.fragment) not in target_anchors:
                        issues.append(
                            f"{relative_source}:{line_number}: "
                            f"missing Markdown heading anchor: {target}"
                        )

    return issues


def run_command(command: list[str]) -> int:
    print(f"\n> {' '.join(command)}", flush=True)
    result = subprocess.run(command, cwd=ROOT, check=False)

    if result.returncode != 0:
        print(
            f"Command failed with exit code {result.returncode}.",
            file=sys.stderr,
        )

    return result.returncode


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", required=True, help="Base ref for changed-path checks.")
    parser.add_argument("--head", default="HEAD", help="Head ref for changed-path checks.")
    parser.add_argument("--branch", default="", help="Current branch name.")
    parser.add_argument("--check-branch", action="store_true")
    parser.add_argument("--godot", default="godot", help="Godot .NET executable.")
    parser.add_argument("--dotnet", default="dotnet", help=".NET executable.")
    parser.add_argument("--static-only", action="store_true")
    args = parser.parse_args()

    try:
        changed_paths = get_changed_paths(args.base, args.head)
    except (OSError, subprocess.CalledProcessError) as error:
        print(f"Could not inspect changed files: {error}", file=sys.stderr)
        return 2

    issues: list[str] = []
    if args.check_branch:
        issues.extend(validate_branch_name(args.branch))

    issues.extend(validate_changed_paths(changed_paths))
    issues.extend(validate_csharp_files())
    issues.extend(validate_scenes())

    try:
        issues.extend(validate_markdown_links())
    except (OSError, UnicodeError, subprocess.CalledProcessError) as error:
        print(f"Markdown validation could not run: {error}", file=sys.stderr)
        return 2

    if issues:
        print("Repository validation failed:")
        for issue in issues:
            print(f"- {issue}")
        return 1

    print(
        f"Static repository validation passed ({len(changed_paths)} changed paths)."
    )
    if args.static_only:
        return 0

    commands = [
        [
            sys.executable,
            "-m",
            "unittest",
            "discover",
            "-s",
            "tools/tests",
            "-p",
            "test_*.py",
            "-v",
        ],
        [sys.executable, "tools/check_github_metadata.py"],
        [sys.executable, "tools/check_scenes.py"],
        [sys.executable, "tools/check_markdown.py"],
        [sys.executable, "tools/check_project_naming.py", "--base", args.base, "--head", args.head, "--branch", args.branch] + (["--check-branch"] if args.check_branch else []),
        [args.godot, "--headless", "--editor", "--path", ".", "--quit"],
        [
            args.dotnet,
            "build",
            "Game.csproj",
            "--configuration",
            "Release",
        ],
        [
            args.dotnet,
            "run",
            "--project",
            "tests/world_clock_checks/world_clock_checks.csproj",
            "--configuration",
            "Release",
        ],
        [
            args.godot,
            "--headless",
            "--build-solutions",
            "--path",
            ".",
            "--quit",
        ],
        [
            args.godot,
            "--headless",
            "--path",
            ".",
            "res://scenes/main_scene_smoke_test.tscn",
        ],
    ]

    for command in commands:
        if run_command(command) != 0:
            return 1

    changed_csharp_paths = [
        path for path in changed_paths if path.lower().endswith(".cs")
    ]
    if changed_csharp_paths:
        for diagnostic in ("IDE1006", "IDE0011", "IDE0040"):
            command = [
                args.dotnet, "format", "style", "Game.csproj",
                "--no-restore", "--verify-no-changes",
                "--diagnostics", diagnostic, "--severity", "warn",
                "--include", *changed_csharp_paths,
            ]
            if run_command(command) != 0:
                return 1

        if run_command([
            args.dotnet, "format", "whitespace", "Game.csproj",
            "--no-restore", "--verify-no-changes",
            "--include", *changed_csharp_paths,
        ]) != 0:
            return 1
    else:
        print("\\nC# style/whitespace checks skipped: no C# files changed.")

    print("\\nAll repository, Godot and .NET checks passed.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
