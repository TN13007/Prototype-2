using System;
using System.Linq;

/// <summary>
/// Resolves interactions for one NPC. NPC state remains owned by NpcState.
/// </summary>
public sealed class NpcInteractionService
{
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

        string message = (wasBusy ? interaction.BusyResult : interaction.FreeResult)
            .Replace("{npc}", npc.DisplayName, StringComparison.Ordinal);

        if (interaction.MakesNpcBusy)
        {
            state.SetBusy(true);
        }

        return new NpcInteractionResult(true, message);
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
