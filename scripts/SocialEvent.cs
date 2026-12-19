using System;

public enum SocialEventType
{
    HelpPromiseMade,
    ConversationStarted
}

/// <summary>
/// Identifies one completed social occurrence and the two characters involved.
/// The event is data only; it is not stored in a global history.
/// </summary>
public sealed record SocialEvent
{
    public string Id { get; }
    public SocialEventType EventType { get; }
    public string ActorId { get; }
    public string TargetId { get; }

    public SocialEvent(string id, SocialEventType eventType, string actorId, string targetId)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("A social event id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(actorId))
        {
            throw new ArgumentException("An actor id is required.", nameof(actorId));
        }

        if (string.IsNullOrWhiteSpace(targetId))
        {
            throw new ArgumentException("A target id is required.", nameof(targetId));
        }

        if (actorId == targetId)
        {
            throw new ArgumentException("A social event must involve two different characters.");
        }

        Id = id;
        EventType = eventType;
        ActorId = actorId;
        TargetId = targetId;
    }

    public bool Involves(string characterId)
    {
        return ActorId == characterId || TargetId == characterId;
    }
}
