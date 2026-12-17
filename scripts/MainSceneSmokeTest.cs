using System;
using Godot;

/// <summary>
/// Verifies that the main scene loads, initializes its C# root and exposes
/// every UI node required by the first-day scenario.
/// </summary>
public partial class MainSceneSmokeTest : Node
{
    public override void _Ready()
    {
        try
        {
            PackedScene mainScene = GD.Load<PackedScene>("res://scenes/main.tscn")
                ?? throw new InvalidOperationException("Could not load res://scenes/main.tscn.");

            Node mainInstance = mainScene.Instantiate();
            if (mainInstance is not Main)
            {
                throw new InvalidOperationException(
                    $"Main scene root must instantiate as Main, but instantiated as {mainInstance.GetType().FullName}."
                );
            }

            AddChild(mainInstance);

            if (!mainInstance.IsInsideTree() || !mainInstance.IsNodeReady())
            {
                throw new InvalidOperationException(
                    "Main scene root did not complete its scene-tree ready lifecycle."
                );
            }

            RequireNode<Label>(mainInstance, "%DayLabel");
            RequireNode<Label>(mainInstance, "%TimeLabel");
            RequireNode<RichTextLabel>(mainInstance, "%StoryText");
            RequireNode<Button>(mainInstance, "%ActionButton");
            RequireNode<Label>(mainInstance, "%StatusLabel");

            GD.Print("MAIN_SCENE_SMOKE_TEST_PASSED");
            GetTree().Quit();
        }
        catch (Exception exception)
        {
            GD.PushError($"Main scene smoke test failed: {exception}");
            GetTree().Quit(1);
        }
    }

    private static void RequireNode<TNode>(Node root, string uniqueName)
        where TNode : Node
    {
        if (root.GetNodeOrNull<TNode>(uniqueName) is null)
        {
            throw new InvalidOperationException(
                $"Main scene must contain a node named {uniqueName} of type {typeof(TNode).Name}."
            );
        }
    }
}
