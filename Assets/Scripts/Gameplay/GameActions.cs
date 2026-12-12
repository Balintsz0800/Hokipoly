/// What the local player's buttons call. The host talks to the rules directly,
/// clients send a packet. Either way the server validates everything.
public static class GameActions
{
    private static bool IsHost => NetworkManager.Instance.isHost;
    private static int Me => NetworkManager.Instance.myId;

    public static void Roll()
    {
        if (IsHost) ServerGame.Current?.OnRoll(Me);
        else ClientSend.Roll();
    }

    public static void BuyDecision(bool buy)
    {
        if (IsHost) ServerGame.Current?.OnBuyDecision(Me, buy);
        else ClientSend.BuyDecision(buy);
    }

    public static void EndTurn()
    {
        if (IsHost) ServerGame.Current?.OnEndTurn(Me);
        else ClientSend.EndTurn();
    }

    public static void PayJail()
    {
        if (IsHost) ServerGame.Current?.OnPayJail(Me);
        else ClientSend.PayJail();
    }

    public static void UseJailCard()
    {
        if (IsHost) ServerGame.Current?.OnUseJailCard(Me);
        else ClientSend.UseJailCard();
    }

    public static void FinderSelect(int tileIndex)
    {
        if (IsHost) ServerGame.Current?.OnFinderSelect(Me, tileIndex);
        else ClientSend.FinderSelect(tileIndex);
    }
}
