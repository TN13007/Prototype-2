#!/usr/bin/env python3
"""Run repository validators and Godot/.NET verification."""
from __future__ import annotations
import argparse, re, subprocess, sys
from pathlib import Path
from urllib.parse import unquote, urlsplit

ROOT = Path(__file__).resolve().parents[1]
SNAKE = re.compile(r"^[a-z][a-z0-9]*(?:_[a-z0-9]+)*$")
PASCAL = re.compile(r"^[A-Z][A-Za-z0-9]*$")
BRANCH = re.compile(r"^(feat|fix|docs|test|refactor|chore)/[1-9][0-9]*-[a-z0-9]+(?:-[a-z0-9]+)*$")
TYPE = re.compile(r"\b(?:class|record|struct)\s+([A-Za-z_][A-Za-z0-9_]*)")
EXT = re.compile(r'^\[(ext_resource|sub_resource)\s+(.*?)\]$')
NODE = re.compile(r'^\[node\s+(.*?)\]$')
HEADER = re.compile(r'^\[gd_scene\s+.*\bformat=3(?:\s|\])')
ATTR = re.compile(r'([A-Za-z_][A-Za-z0-9_]*)="([^"]*)"')
REF = re.compile(r'\b(ExtResource|SubResource)\("([^"]+)"\)')
LINK = re.compile(r'!?\[[^\]]*\]\((<[^>]+>|[^)\s]+)(?:\s+[^)]*)?\)')
HEADING = re.compile(r"^#{1,6}\s+(.+?)\s*#*\s*$")
FENCE = re.compile(r"^\s*(\x60{3,}|~{3,})")

def changed_paths(base, head, root=ROOT):
    result = subprocess.run(["git","diff","--name-only","--diff-filter=ACMR",f"{base}...{head}"], cwd=root, text=True, capture_output=True, check=True)
    return sorted(set(x for x in result.stdout.splitlines() if x))

def validate_branch(branch):
    return [] if BRANCH.fullmatch(branch) else [f"Invalid branch '{branch}'; expected <type>/<issue-number>-<kebab-case-description>."]

def validate_paths(paths):
    issues=[]
    for path in paths:
        parts=Path(path).parts
        if not parts: continue
        if parts[0] in {"scenes","resources","assets"}:
            for folder in parts[1:-1]:
                if not SNAKE.fullmatch(folder): issues.append(f"{path}: directory '{folder}' must use snake_case.")
            if Path(path).suffix.lower() in {".tscn",".tres",".png",".webp",".jpg",".jpeg",".ogg",".wav",".mp3",".ttf",".otf"} and not SNAKE.fullmatch(Path(path).stem):
                issues.append(f"{path}: authored resource filename must use snake_case.")
        if parts[0] in {"scripts","tests"}:
            for folder in parts[1:-1]:
                if not SNAKE.fullmatch(folder): issues.append(f"{path}: directory '{folder}' must use snake_case.")
        if parts[0]=="tools":
            for folder in parts[1:-1]:
                if not SNAKE.fullmatch(folder): issues.append(f"{path}: tool directory '{folder}' must use snake_case.")
            if Path(path).suffix==".py" and not SNAKE.fullmatch(Path(path).stem): issues.append(f"{path}: Python tool filename must use snake_case.")
        if Path(path).suffix==".cs" and not PASCAL.fullmatch(Path(path).stem):
            issues.append(f"{path}: C# source filename must use PascalCase.")
    return issues

def validate_csharp(root=ROOT):
    issues=[]
    for path in sorted(root.rglob("*.cs")):
        if {".git",".godot","bin","obj"}.intersection(path.relative_to(root).parts): continue
        if not PASCAL.fullmatch(path.stem):
            issues.append(f"{path.relative_to(root)}: C# source filename must use PascalCase.")
            continue
        try: source=path.read_text(encoding="utf-8")
        except (OSError,UnicodeError) as error:
            issues.append(f"{path.relative_to(root)}: cannot read C# source: {error}")
            continue
        match=TYPE.search(source)
        if match and match.group(1)!=path.stem:
            issues.append(f"{path.relative_to(root)}: primary type '{match.group(1)}' must match filename '{path.stem}.cs'.")
    return issues

def exact_file(root, relative):
    current=root
    for part in Path(relative).parts:
        if not current.is_dir(): return None
        try: names={entry.name for entry in current.iterdir()}
        except OSError: return None
        if part not in names: return None
        current=current/part
    return current if current.is_file() else None

def validate_scene(scene, root=ROOT):
    try: lines=scene.read_text(encoding="utf-8").splitlines()
    except (OSError,UnicodeError) as error: return [f"{scene}: cannot read scene: {error}"]
    issues=[]; ids={"ext_resource":set(),"sub_resource":set()}; nodes=[]; header_count=0
    for number,raw in enumerate(lines,1):
        line=raw.strip()
        if not line or line.startswith(";"): continue
        if line.startswith("[gd_scene"):
            header_count+=1
            if header_count>1 or not HEADER.match(line): issues.append(f"{scene.relative_to(root)}:{number}: invalid Godot 4 scene header.")
            continue
        match=EXT.fullmatch(line)
        if match:
            kind,attributes=match.groups(); values=dict(ATTR.findall(attributes)); resource_id=values.get("id")
            if not resource_id: issues.append(f"{scene.relative_to(root)}:{number}: resource declaration has no id.")
            elif resource_id in ids[kind]: issues.append(f"{scene.relative_to(root)}:{number}: duplicate resource id '{resource_id}'.")
            else: ids[kind].add(resource_id)
            resource_path=values.get("path","")
            if resource_path.startswith("res://") and exact_file(root,resource_path.removeprefix("res://")) is None:
                issues.append(f"{scene.relative_to(root)}:{number}: missing resource or wrong path case: {resource_path}.")
            continue
        match=NODE.fullmatch(line)
        if match:
            values=dict(ATTR.findall(match.group(1))); name=values.get("name",""); parent=values.get("parent","")
            if not name: issues.append(f"{scene.relative_to(root)}:{number}: node has no name."); continue
            if not PASCAL.fullmatch(name): issues.append(f"{scene.relative_to(root)}:{number}: node name '{name}' must use PascalCase.")
            if not values.get("type") and "instance" not in values: issues.append(f"{scene.relative_to(root)}:{number}: node has no type or instance.")
            nodes.append((number,name,parent)); continue
        if line.startswith("["): issues.append(f"{scene.relative_to(root)}:{number}: unsupported or malformed section.")
    if header_count!=1: issues.append(f"{scene.relative_to(root)}: expected exactly one [gd_scene format=3] header.")
    roots=[n for n in nodes if not n[2]]
    if len(roots)!=1: issues.append(f"{scene.relative_to(root)}: expected exactly one root node, found {len(roots)}.")
    paths=set()
    for _,name,parent in nodes:
        value=name if not parent or parent=="." else f"{parent}/{name}"
        if value in paths: issues.append(f"{scene.relative_to(root)}: duplicate node path '{value}'.")
        paths.add(value)
    for number,_,parent in nodes:
        if parent and parent!="." and parent not in paths: issues.append(f"{scene.relative_to(root)}:{number}: parent path '{parent}' does not exist.")
    for number,line in enumerate(lines,1):
        for kind,resource_id in REF.findall(line.split(";",1)[0]):
            section="ext_resource" if kind=="ExtResource" else "sub_resource"
            if resource_id not in ids[section]: issues.append(f"{scene.relative_to(root)}:{number}: {kind} references unknown id '{resource_id}'.")
    return issues

def validate_scenes(root=ROOT):
    excluded={".git",".godot","bin","obj"}
    scenes=[p for p in root.rglob("*.tscn") if not excluded.intersection(p.relative_to(root).parts)]
    return [issue for scene in sorted(scenes) for issue in validate_scene(scene,root)]

def lines_without_fences(content):
    output=[]; marker=""; size=0
    for line in content.splitlines():
        match=FENCE.match(line)
        if match:
            token=match.group(1)
            if not marker: marker=token[0]; size=len(token)
            elif token[0]==marker and len(token)>=size: marker=""; size=0
            continue
        if not marker: output.append(line)
    return output

def slug(heading):
    heading=re.sub(r"\x60([^\x60]+)\x60",r"\1",heading)
    heading=re.sub(r"!\[([^\]]+)\]\([^)]*\)",r"\1",heading)
    heading=heading.replace("*","").replace("_","").lower()
    heading=re.sub(r"[^\w\- ]","",heading,flags=re.UNICODE)
    return re.sub(r"\s+","-",heading).strip("-")

def anchors(content):
    found=set(); counts={}
    for line in lines_without_fences(content):
        match=HEADING.match(line)
        if not match: continue
        base=slug(match.group(1)); count=counts.get(base,0); counts[base]=count+1
        found.add(base if count==0 else f"{base}-{count}")
    return found

def markdown_files(root=ROOT):
    result=subprocess.run(["git","ls-files","--cached","--others","--exclude-standard"],cwd=root,text=True,capture_output=True,check=True)
    return sorted(root/p for p in set(result.stdout.splitlines()) if p.lower().endswith(".md"))

def validate_markdown(root=ROOT):
    files=markdown_files(root); known={p.resolve() for p in files}; issues=[]
    for source in files:
        if not source.is_file(): continue
        relative=source.relative_to(root).as_posix()
        for number,raw in enumerate(lines_without_fences(source.read_text(encoding="utf-8")),1):
            line=re.sub(r"\x60+[^\x60]*\x60+","",raw)
            for match in LINK.finditer(line):
                target=match.group(1).strip("<>"); parsed=urlsplit(target)
                if parsed.scheme or parsed.netloc: continue
                raw_path=unquote(parsed.path)
                destination=(source.parent/raw_path).resolve() if raw_path else source.resolve()
                try: destination.relative_to(root.resolve())
                except ValueError:
                    issues.append(f"{relative}:{number}: link escapes repository: {target}"); continue
                if destination.is_dir(): continue
                if destination not in known or not destination.is_file():
                    issues.append(f"{relative}:{number}: missing relative link target: {target}"); continue
                if parsed.fragment and destination.suffix.lower()==".md":
                    if unquote(parsed.fragment) not in anchors(destination.read_text(encoding="utf-8")):
                        issues.append(f"{relative}:{number}: missing Markdown heading anchor: {target}")
    return issues

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base",required=True); parser.add_argument("--head",default="HEAD")
    parser.add_argument("--branch",default=""); parser.add_argument("--check-branch",action="store_true")
    parser.add_argument("--godot",default="godot"); parser.add_argument("--dotnet",default="dotnet")
    parser.add_argument("--static-only",action="store_true"); args=parser.parse_args()
    try: changed=changed_paths(args.base,args.head)
    except (subprocess.CalledProcessError,OSError) as error:
        print(f"Could not inspect changed files: {error}",file=sys.stderr); return 2
    issues=[]
    if args.check_branch: issues.extend(validate_branch(args.branch))
    issues.extend(validate_paths(changed)); issues.extend(validate_csharp())
    issues.extend(validate_scenes())
    try: issues.extend(validate_markdown())
    except (OSError,UnicodeError,subprocess.CalledProcessError) as error:
        print(f"Markdown validation could not run: {error}",file=sys.stderr); return 2
    if issues:
        print("Repository validation failed:")
        for issue in issues: print(f"- {issue}")
        return 1
    print(f"Static repository validation passed ({len(changed)} changed paths).")
    if args.static_only: return 0
    commands=[
        [sys.executable,"-m","unittest","discover","-s","tools/tests","-p","test_*.py","-v"],
        [args.godot,"--headless","--editor","--path",".","--quit"],
        [args.dotnet,"build","Game.csproj","--configuration","Release"],
        [args.dotnet,"run","--project","tests/world_clock_checks/world_clock_checks.csproj","--configuration","Release"],
        [args.godot,"--headless","--build-solutions","--path",".","--quit"],
        [args.godot,"--headless","--path",".","res://scenes/main_scene_smoke_test.tscn"],
    ]
    for command in commands:
        print("\n> "+" ".join(command),flush=True)
        result=subprocess.run(command,cwd=ROOT,check=False)
        if result.returncode:
            print(f"Command failed with exit code {result.returncode}.",file=sys.stderr); return 1
    print("\nAll repository, Godot and .NET checks passed.")
    return 0

if __name__=="__main__":
    raise SystemExit(main())
