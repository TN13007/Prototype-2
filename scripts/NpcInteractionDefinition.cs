/// <summary>
/// Describes when one NPC interaction is available and the immediate response it produces.
/// </summary>
public sealed record NpcInteractionDefinition(
    string Id,
    string Label,
    bool AvailableWhileBusy,
    bool MakesNpcBusy,
    string BusyResult,
    string FreeResult,
    string? RememberedResult = null,
    SocialEventType? CreatesEventType = null
);
