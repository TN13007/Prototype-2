using System;

/// <summary>
/// Identifies an NPC independently from the rules that govern their behavior.
/// </summary>
public sealed record NpcProfile
{
    public string Id { get; }

    public string DisplayName { get; }

    public NpcProfile(string id, string displayName)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("An NPC id is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("An NPC display name is required.", nameof(displayName));
        }

        Id = id;
        DisplayName = displayName;
    }
}
