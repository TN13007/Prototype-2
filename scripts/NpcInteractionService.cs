using System;
using System.Linq;

/// <summary>
/// Resolves NPC interactions and coordinates consequences owned by social state objects.
/// </summary>
public sealed class NpcInteractionService
{
    private readonly string _playerId;
    private readonly RelationshipState _relationshipState;
    private readonly NpcKnowledge _npcKnowledge;
    private readonly NpcMemory _npcMemory;

    public NpcInteractionService(
        string playerId,
        RelationshipState relationshipState,
        NpcKnowledge npcKnowledge,
        NpcMemory npcMemory
    )
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            throw new ArgumentException("A player id is required.", nameof(playerId));
        }

        ArgumentNullException.ThrowIfNull(relationshipState);
        ArgumentNullException.ThrowIfNull(npcKnowledge);
        ArgumentNullException.ThrowIfNull(npcMemory);

        _playerId = playerId;
        _relationshipState = relationshipState;
        _npcKnowledge = npcKnowledge;
        _npcMemory = npcMemory;
    }

    public NpcInteractionDefinition[] GetAvailableInteractions(NpcState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return NpcInteractionCatalog.Interactions
            .Where(interaction => interaction.AvailableWhileBusy || !state.IsBusy)
            .ToArray();
    }

    public NpcInteractionResult TryExecute(
        NpcProfile npc,
        NpcState state,
        string interactionId
    )
    {
        ArgumentNullException.ThrowIfNull(npc);
        ArgumentNullException.ThrowIfNull(state);

        if (
            _npcKnowledge.CharacterId != npc.Id ||
            _npcMemory.CharacterId != npc.Id ||
            !_relationshipState.IncludesPair(_playerId, npc.Id)
        )
        {
            return Rejected("Dữ liệu quan hệ và ghi nhớ không thuộc NPC đang chọn.");
        }

        if (string.IsNullOrWhiteSpace(interactionId))
        {
            return Rejected("Tương tác không hợp lệ.");
        }

        NpcInteractionDefinition? interaction = NpcInteractionCatalog.Interactions
            .FirstOrDefault(candidate => candidate.Id == interactionId);

        if (interaction is null)
        {
            return Rejected("Tương tác này không tồn tại.");
        }

        bool wasBusy = state.IsBusy;
        if (wasBusy && !interaction.AvailableWhileBusy)
        {
            return Rejected("NPC hiện đang bận và chưa thể thực hiện tương tác này.");
        }

        if (
            interaction.CreatesEventType is { } eventType &&
            !TryRecordSocialEvent(npc, eventType)
        )
        {
            return Rejected("Không thể ghi nhận kết quả tương tác này.");
        }

        string responseTemplate =
            interaction.RememberedResult is not null &&
            _npcMemory.RemembersPromiseMadeTo(_playerId)
                ? interaction.RememberedResult
                : wasBusy ? interaction.BusyResult : interaction.FreeResult;

        string message = responseTemplate.Replace(
            "{npc}",
            npc.DisplayName,
            StringComparison.Ordinal
        );

        if (interaction.MakesNpcBusy)
        {
            state.SetBusy(true);
        }

        return new NpcInteractionResult(true, message);
    }

    private bool TryRecordSocialEvent(NpcProfile npc, SocialEventType eventType)
    {
        if (eventType != SocialEventType.HelpPromiseMade)
        {
            return false;
        }

        SocialEvent socialEvent = new(
            Guid.NewGuid().ToString("N"),
            eventType,
            npc.Id,
            _playerId
        );

        if (!_relationshipState.TryRecordFact(socialEvent))
        {
            return false;
        }

        if (!_npcKnowledge.TryLearnFromDirectExperience(socialEvent))
        {
            throw new InvalidOperationException("The NPC could not learn from its own promise.");
        }

        if (!_npcMemory.TryRemember(socialEvent, _npcKnowledge))
        {
            throw new InvalidOperationException("The NPC could not remember its own promise.");
        }

        return true;
    }

    private static NpcInteractionResult Rejected(string message)
    {
        return new NpcInteractionResult(false, message);
    }
}

/// <summary>
/// Reports whether an NPC interaction was accepted and its immediate narrative result.
/// </summary>
public sealed record NpcInteractionResult(bool Succeeded, string Message);
