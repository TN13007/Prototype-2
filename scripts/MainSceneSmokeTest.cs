using System;
using Godot;

/// <summary>
/// Verifies that the configured main scene can instantiate its C# root script.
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
            GD.Print("MAIN_SCENE_SMOKE_TEST_PASSED");
            GetTree().Quit();
        }
        catch (Exception exception)
        {
            GD.PushError($"Main scene smoke test failed: {exception}");
            GetTree().Quit(1);
        }
    }
}
