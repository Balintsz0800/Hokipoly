public static class ServerSend
{
    private static Server Server => NetworkManager.Instance.Server;

    public static void Id(int playerId)
    {
        Server.SendPacketTo(ServerPacketId.Id, playerId, writer =>
        {
            writer.Put((ushort)playerId);
        });
    }

    public static void PlayerJoined(int playerId, string username, int tokenID, bool ready)
    {
        Server.SendPacketToAllExcept(ServerPacketId.PlayerJoined, playerId, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put(username);
            writer.Put(tokenID);
            writer.Put(ready);
        });
    }

    public static void PlayerJoined(int target, int playerId, string username, int tokenID, bool ready)
    {
        Server.SendPacketTo(ServerPacketId.PlayerJoined, target, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put(username);
            writer.Put(tokenID);
            writer.Put(ready);
        });
    }

    public static void PlayerLeft(int playerId)
    {
        Server.SendPacketToAllExcept(
            ServerPacketId.PlayerLeft, playerId, writer => writer.Put((ushort)playerId));
    }

    public static void PlayerReady(int playerId, bool ready)
    {
        Server.SendPacketToAll(ServerPacketId.PlayerReady, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put(ready);
        });
    }

    public static void PlayerTokenSelected(int playerId, int tokenID)
    {
        Server.SendPacketToAll(ServerPacketId.PlayerTokenSelected, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put(tokenID);
        });
    }

    public static void StartGame()
    {
        Server.SendPacketToAll(ServerPacketId.StartGame);
    }

    public static void PlayerTurn(int playerId)
    {
        Server.SendPacketToAll(ServerPacketId.PlayerTurn, writer => writer.Put((ushort)playerId));
    }

    public static void MovePlayer(int playerId, int cell, MoveMode mode)
    {
        Server.Broadcast(ServerPacketId.MovePlayer, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put((ushort)cell);
            writer.Put((byte)mode);
        });
    }

    public static void UpdateMoney(int playerId, int money)
    {
        Server.Broadcast(ServerPacketId.UpdateMoney, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put(money);
        });
    }

    public static void DiceRolled(int playerId, int die1, int die2)
    {
        Server.Broadcast(ServerPacketId.DiceRolled, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put((byte)die1);
            writer.Put((byte)die2);
        });
    }

    public static void SendTurnPhase(int playerId, TurnPhase phase, int phaseArgument)
    {
        Server.Broadcast(ServerPacketId.TurnPhase, writer =>
        {
            writer.Put((ushort)playerId);
            writer.Put((byte)phase);
            writer.Put(phaseArgument);
        });
    }

    public static void PropertyOwner(int tileIndex, int ownerId)
    {
        Server.Broadcast(ServerPacketId.PropertyOwner, writer =>
        {
            writer.Put((ushort)tileIndex);
            writer.Put(ownerId);
        });
    }

    public static void PlayerStatus(Player player)
    {
        Server.Broadcast(ServerPacketId.PlayerStatus, writer =>
        {
            writer.Put((ushort)player.id);
            writer.Put(player.jailed);
            writer.Put((byte)player.jailTurns);
            writer.Put((byte)player.jailCards);
            writer.Put(player.bankrupt);
        });
    }

    public static void GameMessage(string message)
    {
        Server.Broadcast(ServerPacketId.GameMessage, writer => writer.Put(message));
    }

    public static void GameOver(int winnerId)
    {
        Server.Broadcast(ServerPacketId.GameOver, writer => writer.Put(winnerId));
    }
}