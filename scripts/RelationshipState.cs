using System;
using System.Collections.Generic;

public sealed record RelationshipFact(
    string EventId,
    SocialEventType EventType,
    string ActorId,
    string TargetId
);

/// <summary>
/// Stores facts for one character pair. It does not calculate affinity or trust.
/// </summary>
public sealed class RelationshipState
{
    private readonly HashSet<string> _eventIds = new(StringComparer.Ordinal);
    private readonly List<RelationshipFact> _facts = new();

    public string FirstCharacterId { get; }
    public string SecondCharacterId { get; }
    public IReadOnlyList<RelationshipFact> Facts => _facts.AsReadOnly();

    public RelationshipState(string firstCharacterId, string secondCharacterId)
    {
        if (string.IsNullOrWhiteSpace(firstCharacterId))
        {
            throw new ArgumentException("A character id is required.", nameof(firstCharacterId));
        }

        if (string.IsNullOrWhiteSpace(secondCharacterId))
        {
            throw new ArgumentException("A character id is required.", nameof(secondCharacterId));
        }

        if (firstCharacterId == secondCharacterId)
        {
            throw new ArgumentException("A relationship requires two different characters.");
        }

        FirstCharacterId = firstCharacterId;
        SecondCharacterId = secondCharacterId;
    }

    public bool IncludesPair(string firstCharacterId, string secondCharacterId)
    {
        return
            (FirstCharacterId == firstCharacterId && SecondCharacterId == secondCharacterId) ||
            (FirstCharacterId == secondCharacterId && SecondCharacterId == firstCharacterId);
    }

    public bool TryRecordFact(SocialEvent socialEvent)
    {
        ArgumentNullException.ThrowIfNull(socialEvent);

        if (!IncludesPair(socialEvent.ActorId, socialEvent.TargetId))
        {
            return false;
        }

        if (!_eventIds.Add(socialEvent.Id))
        {
            return false;
        }

        _facts.Add(
            new RelationshipFact(
                socialEvent.Id,
                socialEvent.EventType,
                socialEvent.ActorId,
                socialEvent.TargetId
            )
        );

        return true;
    }
}
