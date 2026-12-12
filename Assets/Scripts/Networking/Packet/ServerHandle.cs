using LiteNetLib;
using LiteNetLib.Utils;

public static class ServerHandle
{
    public static void Username(NetPeer sender, NetDataReader reader)
    {
        string username = reader.GetString();
        int playerId = sender.Id;

        ServerSend.Id(playerId);
        NetworkManager.Instance.OnPlayerJoined(playerId, username);
    }

    public static void Ready(NetPeer sender, NetDataReader reader)
    {
        ToggleReady(sender.Id);
    }

    public static void ToggleReady(int playerID)
    {
        if (ServerGame.Current != null)
        {
            return;
        }

        if (!PlayerManager.Instance.TryGetPlayer(playerID, out Player player))
        {
            return;
        }

        if (!player.ready && player.tokenID < 0)
        {
            return;
        }

        player.ready = !player.ready;

        ServerSend.PlayerReady(playerID, player.ready);
        UIManager.Instance.LobbyUI.PlayerReady(playerID, player.ready);
    }

    public static void SelectToken(NetPeer sender, NetDataReader reader)
    {
        int tokenId = reader.GetInt();
        SelectToken(sender.Id, tokenId);
    }

    public static void SelectToken(int playerID, int tokenID)
    {
        if (ServerGame.Current != null)
        {
            return;
        }

        if (!PlayerManager.Instance.TryGetPlayer(playerID, out Player player))
        {
            return;
        }

        if (player.ready)
        {
            return;
        }

        var lobby = UIManager.Instance.LobbyUI;

        if (tokenID < 0 || tokenID >= lobby.TokenCount)
        {
            return;
        }

        if (PlayerManager.Instance.IsTokenTaken(tokenID, playerID))
        {
            return;
        }

        player.tokenID = tokenID;

        ServerSend.PlayerTokenSelected(playerID, tokenID);
        lobby.RefreshLobbyUI();
    }

    public static void Roll(NetPeer sender, NetDataReader reader)
    {
        ServerGame.Current?.OnRoll(sender.Id);
    }

    public static void BuyDecision(NetPeer sender, NetDataReader reader)
    {
        bool buy = reader.GetBool();
        ServerGame.Current?.OnBuyDecision(sender.Id, buy);
    }

    public static void EndTurn(NetPeer sender, NetDataReader reader)
    {
        ServerGame.Current?.OnEndTurn(sender.Id);
    }

    public static void PayJail(NetPeer sender, NetDataReader reader)
    {
        ServerGame.Current?.OnPayJail(sender.Id);
    }

    public static void UseJailCard(NetPeer sender, NetDataReader reader)
    {
        ServerGame.Current?.OnUseJailCard(sender.Id);
    }

    public static void FinderSelect(NetPeer sender, NetDataReader reader)
    {
        int tileIndex = reader.GetUShort();
        ServerGame.Current?.OnFinderSelect(sender.Id, tileIndex);
    }
}