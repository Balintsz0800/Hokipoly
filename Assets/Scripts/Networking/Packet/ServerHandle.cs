using LiteNetLib;
using LiteNetLib.Utils;
using UnityEngine;

public static class ServerHandle
{
    public static void Username(NetPeer sender, NetDataReader reader)
    {
        string username = reader.GetString();

        NetworkManager.Instance.OnPlayerJoined(sender.Id, username);
    }

    public static void Ready(NetPeer sender, NetDataReader reader)
    {
        ToggleReady(sender.Id);   
    }

    private static void ToggleReady(int playerID)
    {
        if (!PlayerManager.Instance.TryGetPlayer(playerID, out Player player))
        {
            return;
        }

        bool newReadyState = !player.ready;

        if (newReadyState && player.tokenID < 0)
        {
            return;
        }
        
        player.ready = newReadyState;
        
        ServerSend.PlayerReady(playerID, newReadyState);
        UIManager.Instance.LobbyUI.PlayerReady(playerID, newReadyState);
    }

    public static void SelectToken(NetPeer sender, NetDataReader reader)
    {
        int tokenID = reader.GetInt();
        SelectToken(sender.Id, tokenID);
    }

    public static void SelectToken(int tokenID, int playerID)
    {
        if (!PlayerManager.Instance.TryGetPlayer(playerID, out Player player))
        {
            return;
        }

        if (player.ready)
        {
            return;
        }

        if (tokenID < 0 || tokenID >= UIManager.Instance.LobbyUI.TokenCount)
        {
            return;
        }

        if (PlayerManager.Instance.IsTokenTaken(tokenID, playerID))
        {
            return;
        }
        
        player.tokenID = tokenID;
        
        ServerSend.PlayerTokenSelected(playerID, tokenID);
        UIManager.Instance.LobbyUI.RefreshLobbyUI();
    }

    public static void Roll(NetPeer sender, NetDataReader reader)
    {
        Debug.Log($"Player{sender.Id} rolled");
    }
}