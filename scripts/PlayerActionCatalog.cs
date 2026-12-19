using System.Collections.Generic;

/// <summary>
/// Contains the small set of player actions supported by the current vertical slice.
/// </summary>
public static class PlayerActionCatalog
{
    private static readonly IReadOnlyList<PlayerActionDefinition> _actions =
        System.Array.AsReadOnly(
            new[]
            {
                new PlayerActionDefinition(
                    "train",
                    "Tập luyện",
                    60,
                    1,
                    20,
                    0,
                    80,
                    "Bạn đã hoàn thành buổi tập. Tiến trình luyện tập tăng 1, mức mệt mỏi tăng 20."
                ),
                new PlayerActionDefinition(
                    "rest",
                    "Nghỉ ngơi",
                    60,
                    0,
                    -20,
                    20,
                    PlayerState.MaximumFatigue,
                    "Bạn đã nghỉ ngơi. Mức mệt mỏi giảm 20."
                )
            });

    public static IReadOnlyList<PlayerActionDefinition> Actions => _actions;
}
