using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Retains only selected meaningful events that this NPC already knows.
/// </summary>
public sealed class NpcMemory
{
    private readonly HashSet<string> _eventIds = new(StringComparer.Ordinal);
    private readonly List<SocialEvent> _memories = new();

    public string CharacterId { get; }
    public IReadOnlyList<SocialEvent> Memories => _memories.AsReadOnly();

    public NpcMemory(string characterId)
    {
        if (string.IsNullOrWhiteSpace(characterId))
        {
            throw new ArgumentException("An NPC id is required.", nameof(characterId));
        }

        CharacterId = characterId;
    }

    public bool TryRemember(SocialEvent socialEvent, NpcKnowledge knowledge)
    {
        ArgumentNullException.ThrowIfNull(socialEvent);
        ArgumentNullException.ThrowIfNull(knowledge);

        if (
            knowledge.CharacterId != CharacterId ||
            !knowledge.TryGetRecord(socialEvent.Id, out KnowledgeRecord? knowledgeRecord) ||
            knowledgeRecord is null ||
            knowledgeRecord.SocialEvent != socialEvent ||
            socialEvent.EventType != SocialEventType.HelpPromiseMade ||
            socialEvent.ActorId != CharacterId
        )
        {
            return false;
        }

        if (!_eventIds.Add(socialEvent.Id))
        {
            return false;
        }

        _memories.Add(socialEvent);
        return true;
    }

    public bool RemembersPromiseMadeTo(string characterId)
    {
        return _memories.Any(
            memory =>
                memory.EventType == SocialEventType.HelpPromiseMade &&
                memory.ActorId == CharacterId &&
                memory.TargetId == characterId
        );
    }
}
