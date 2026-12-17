"""Unit tests for repository validation helpers."""
from __future__ import annotations

import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
import validate


class BranchTests(unittest.TestCase):
    def test_valid_issue_branch(self):
        self.assertEqual([], validate.validate_branch_name("feat/12-first-day-scenario"))

    def test_branch_requires_issue_number(self):
        self.assertTrue(validate.validate_branch_name("feat/first-day-scenario"))


class PathTests(unittest.TestCase):
    def test_snake_case_resource_names(self):
        self.assertEqual([], validate.validate_changed_paths([
            "scenes/main_scene.tscn",
            "assets/player_portrait.png",
        ]))

    def test_csharp_file_uses_pascal_case(self):
        self.assertTrue(validate.validate_changed_paths(["scripts/main.cs"]))


class CSharpTests(unittest.TestCase):
    def test_class_must_match_filename(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            (root / "Main.cs").write_text(
                "public partial class Other : Node {}", encoding="utf-8"
            )
            self.assertTrue(validate.validate_csharp_files(root))

    def test_matching_class_and_filename(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            (root / "Main.cs").write_text(
                "public partial class Main : Node {}", encoding="utf-8"
            )
            self.assertEqual([], validate.validate_csharp_files(root))


class SceneTests(unittest.TestCase):
    def test_missing_parent_is_detected(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            scene = root / "main.tscn"
            scene.write_text(
                '[gd_scene format=3]\n'
                '[node name="Main" type="Node"]\n'
                '[node name="Child" type="Node" parent="Missing"]\n',
                encoding="utf-8",
            )
            issues = validate.validate_scene_file(scene, root)
            self.assertTrue(any(
                "parent path 'Missing' does not exist" in issue for issue in issues
            ))

    def test_missing_resource_id_is_detected(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            scene = root / "main.tscn"
            scene.write_text(
                '[gd_scene format=3]\n'
                '[node name="Main" type="Node"]\n'
                'script = ExtResource("missing")\n',
                encoding="utf-8",
            )
            issues = validate.validate_scene_file(scene, root)
            self.assertTrue(any("unknown id 'missing'" in issue for issue in issues))

    def test_instanced_scene_node_is_valid(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            child_scene = root / "child.tscn"
            child_scene.write_text(
                '[gd_scene format=3]\n'
                '[node name="ChildRoot" type="Node"]\n',
                encoding="utf-8",
            )
            scene = root / "main.tscn"
            scene.write_text(
                '[gd_scene load_steps=2 format=3]\n'
                '[ext_resource type="PackedScene" path="res://child.tscn" id="1_child"]\n'
                '[node name="Main" type="Node"]\n'
                '[node name="Child" parent="." instance=ExtResource("1_child")]\n',
                encoding="utf-8",
            )
            self.assertEqual([], validate.validate_scene_file(scene, root))


class MarkdownTests(unittest.TestCase):
    def test_relative_link_to_csharp_file_is_valid(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            (root / "scripts").mkdir()
            (root / "scripts" / "Main.cs").write_text("class Main {}", encoding="utf-8")
            (root / "README.md").write_text("[Main](scripts/Main.cs)", encoding="utf-8")
            subprocess.run(
                ["git", "init", "--quiet"],
                cwd=root,
                check=True,
                capture_output=True,
            )
            self.assertEqual([], validate.validate_markdown_links(root))

    def test_missing_relative_link_is_reported(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            (root / "README.md").write_text("[Missing](scripts/Missing.cs)", encoding="utf-8")
            subprocess.run(
                ["git", "init", "--quiet"],
                cwd=root,
                check=True,
                capture_output=True,
            )
            self.assertTrue(validate.validate_markdown_links(root))

    def test_heading_slug(self):
        self.assertEqual("project-status", validate.markdown_slug("Project Status"))

    def test_duplicate_heading_anchor(self):
        self.assertEqual(
            {"setup", "setup-1"},
            validate.get_markdown_anchors("# Setup\n\n# Setup"),
        )


if __name__ == "__main__":
    unittest.main()
