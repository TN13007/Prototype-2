/// <summary>
/// Owns the current mutable context used by NPC interactions.
/// </summary>
public sealed class NpcState
{
    public bool IsBusy { get; private set; }

    public NpcState(bool isBusy = false)
    {
        IsBusy = isBusy;
    }

    public void SetBusy(bool isBusy)
    {
        IsBusy = isBusy;
    }
}
