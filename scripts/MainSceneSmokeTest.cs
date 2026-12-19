using System;
using Godot;

/// <summary>
/// Verifies that the main scene loads, initializes its C# root and exposes
/// the player-state and contextual NPC interaction UI required by the first gameplay slice.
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
            RequireNode<Label>(mainInstance, "%TrainingLabel");
            RequireNode<Label>(mainInstance, "%FatigueLabel");
            RequireNode<RichTextLabel>(mainInstance, "%StoryText");

            VBoxContainer actionList = RequireNode<VBoxContainer>(mainInstance, "%ActionList");
            if (actionList.GetChildCount() != 2)
            {
                throw new InvalidOperationException(
                    $"Main scene must initially expose two player actions, but exposed {actionList.GetChildCount()}."
                );
            }

            RequireNode<Label>(mainInstance, "%NpcNameLabel");
            RequireNode<Label>(mainInstance, "%NpcStatusLabel");
            RequireNode<Button>(mainInstance, "%NpcStateToggleButton");

            HBoxContainer npcInteractionList =
                RequireNode<HBoxContainer>(mainInstance, "%NpcInteractionList");
            if (npcInteractionList.GetChildCount() != 3)
            {
                throw new InvalidOperationException(
                    $"A free sample NPC must initially expose three interactions, but exposed {npcInteractionList.GetChildCount()}."
                );
            }

            GD.Print("MAIN_SCENE_SMOKE_TEST_PASSED");
            GetTree().Quit();
        }
        catch (Exception exception)
        {
            GD.PushError($"Main scene smoke test failed: {exception}");
            GetTree().Quit(1);
        }
    }

    private static TNode RequireNode<TNode>(Node root, string uniqueName)
        where TNode : Node
    {
        return root.GetNodeOrNull<TNode>(uniqueName)
            ?? throw new InvalidOperationException(
                $"Main scene must contain a node named {uniqueName} of type {typeof(TNode).Name}."
            );
    }
}
