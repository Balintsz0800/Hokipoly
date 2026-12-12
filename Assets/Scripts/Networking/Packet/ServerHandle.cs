using LiteNetLib;
using LiteNetLib.Utils;
using UnityEngine;

public static class ServerHandle
{
    public static void Username(NetPeer sender, NetDataReader reader)
    {
        string username = reader.GetString();

        // FIX: tell the client its own id before any PlayerJoined packets
        // (same reliable-ordered channel, so it arrives first).
        ServerSend.Id(sender.Id);

        NetworkManager.Instance.OnPlayerJoined(sender.Id, username);
    }

    public static void Ready(NetPeer sender, NetDataReader reader)
    {
        ToggleReady(sender.Id);
    }

    // FIX: public so the host's own Ready button can use the same authoritative path.
    public static void ToggleReady(int playerID)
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
        UIManager.Instance.LobbyUI.PlayerReady(playerID, newReadyState); // also re-checks the Start button
    }

    public static void SelectToken(NetPeer sender, NetDataReader reader)
    {
        int tokenID = reader.GetInt();
        SelectToken(sender.Id, tokenID);
    }

    // FIX: parameter order was (tokenID, playerID) while every caller passes (playerID, tokenID).
    public static void SelectToken(int playerID, int tokenID)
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