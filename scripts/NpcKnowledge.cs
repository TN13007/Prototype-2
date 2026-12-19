using System;
using System.Collections.Generic;

public enum KnowledgeSource
{
    DirectExperience,
    Witnessed,
    Told
}

public sealed record KnowledgeRecord(
    SocialEvent SocialEvent,
    KnowledgeSource Source,
    string? SourceCharacterId
);

/// <summary>
/// Stores only the events one NPC has explicitly learned about.
/// </summary>
public sealed class NpcKnowledge
{
    private readonly Dictionary<string, KnowledgeRecord> _records = new(StringComparer.Ordinal);

    public string CharacterId { get; }
    public IReadOnlyCollection<KnowledgeRecord> Records => _records.Values;

    public NpcKnowledge(string characterId)
    {
        if (string.IsNullOrWhiteSpace(characterId))
        {
            throw new ArgumentException("An NPC id is required.", nameof(characterId));
        }

        CharacterId = characterId;
    }

    public bool Knows(string eventId)
    {
        return _records.ContainsKey(eventId);
    }

    public bool TryGetRecord(string eventId, out KnowledgeRecord? record)
    {
        return _records.TryGetValue(eventId, out record);
    }

    public bool TryLearnFromDirectExperience(SocialEvent socialEvent)
    {
        ArgumentNullException.ThrowIfNull(socialEvent);

        if (!socialEvent.Involves(CharacterId))
        {
            return false;
        }

        return TryAdd(socialEvent, KnowledgeSource.DirectExperience, null);
    }

    public bool TryLearnFromWitnessing(SocialEvent socialEvent)
    {
        ArgumentNullException.ThrowIfNull(socialEvent);

        if (socialEvent.Involves(CharacterId))
        {
            return false;
        }

        return TryAdd(socialEvent, KnowledgeSource.Witnessed, null);
    }

    public bool TryLearnFromBeingTold(SocialEvent socialEvent, string tellerCharacterId)
    {
        ArgumentNullException.ThrowIfNull(socialEvent);

        if (
            string.IsNullOrWhiteSpace(tellerCharacterId) ||
            tellerCharacterId == CharacterId
        )
        {
            return false;
        }

        return TryAdd(socialEvent, KnowledgeSource.Told, tellerCharacterId);
    }

    private bool TryAdd(
        SocialEvent socialEvent,
        KnowledgeSource source,
        string? sourceCharacterId
    )
    {
        if (_records.ContainsKey(socialEvent.Id))
        {
            return false;
        }

        _records.Add(
            socialEvent.Id,
            new KnowledgeRecord(socialEvent, source, sourceCharacterId)
        );

        return true;
    }
}
