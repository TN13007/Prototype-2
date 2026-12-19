using System;

/// <summary>
/// Owns the player's persistent progression and current fatigue for the first gameplay slice.
/// </summary>
public sealed class PlayerState
{
    public const int MaximumFatigue = 100;

    public int Training { get; private set; }

    public int Fatigue { get; private set; }

    public PlayerState(int training = 0, int fatigue = 20)
    {
        if (training < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(training));
        }

        if (fatigue is < 0 or > MaximumFatigue)
        {
            throw new ArgumentOutOfRangeException(nameof(fatigue));
        }

        Training = training;
        Fatigue = fatigue;
    }

    public bool CanApplyOutcome(int trainingChange, int fatigueChange)
    {
        try
        {
            int nextTraining = checked(Training + trainingChange);
            int nextFatigue = checked(Fatigue + fatigueChange);

            return nextTraining >= 0 && nextFatigue is >= 0 and <= MaximumFatigue;
        }
        catch (OverflowException)
        {
            return false;
        }
    }

    public void ApplyOutcome(int trainingChange, int fatigueChange)
    {
        if (!CanApplyOutcome(trainingChange, fatigueChange))
        {
            throw new InvalidOperationException("The player outcome would create an invalid state.");
        }

        Training = checked(Training + trainingChange);
        Fatigue = checked(Fatigue + fatigueChange);
    }
}
