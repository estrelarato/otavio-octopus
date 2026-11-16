using System;

public static class PlayerObserverManager
{
    public static event Action<int> OnMoedaCollected;
    public static event Action<int> OnEstrelaCollected;
    public static event Action<int, float> OnCooldownChanged;
    public static event Action<int, int> OnRoundsUpdated;

    public static void NotifyMoedaCollected(int playerIndex)
    {
        OnMoedaCollected?.Invoke(playerIndex);
    }

    public static void NotifyEstrelaCollected(int playerIndex)
    {
        OnEstrelaCollected?.Invoke(playerIndex);
    }

    public static void NotifyCooldownChanged(int playerIndex, float progresso)
    {
        OnCooldownChanged?.Invoke(playerIndex, progresso);
    }

    public static void NotifyRoundsUpdated(int roundsP1, int roundsP2)
    {
        OnRoundsUpdated?.Invoke(roundsP1, roundsP2);
    }
}