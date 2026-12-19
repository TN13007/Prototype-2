/// <summary>
/// Describes one supported player action and its deterministic first-slice outcome.
/// </summary>
public sealed record PlayerActionDefinition(
    string Id,
    string Label,
    long DurationMinutes,
    int TrainingChange,
    int FatigueChange,
    int MinimumFatigue,
    int MaximumFatigue,
    string ResultText
);
