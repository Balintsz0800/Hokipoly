using LiteNetLib.Utils;

public static class ClientHandle
{
    public static void Id(NetDataReader reader)
    {
        int playerId = reader.GetUShort();

        NetworkManager.Instance.myId = playerId;
        UIManager.Instance.LobbyUI.RefreshLobbyUI();
    }

    public static void PlayerJoined(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        string username = reader.GetString();
        int tokenId = reader.GetInt();
        bool ready = reader.GetBool();

        NetworkManager.Instance.OnPlayerJoined(playerId, username, tokenId, ready);
    }

    public static void PlayerLeft(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        NetworkManager.Instance.OnPlayerLeft(playerId);
    }

    public static void PlayerReady(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        bool ready = reader.GetBool();

        UIManager.Instance.LobbyUI.PlayerReady(playerId, ready);
    }

    public static void PlayerTokenSelected(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        int tokenId = reader.GetInt();

        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.tokenID = tokenId;
        }

        UIManager.Instance.LobbyUI.RefreshLobbyUI();
    }

    public static void StartGame(NetDataReader reader)
    {
        GameManager.Instance.OnGameStarted();
    }

    public static void PlayerTurn(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        GameManager.Instance.PlayersTurn(playerId);
    }

    public static void MovePlayer(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        int cell = reader.GetUShort();
        MoveMode mode = (MoveMode)reader.GetByte();

        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.currentCell = cell;
        }

        GameManager.Instance.OnMovePlayer(playerId, cell, mode);
    }

    public static void UpdateMoney(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        int money = reader.GetInt();

        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.money = money;
        }

        GameManager.Instance.OnMoneyChanged(playerId, money);
    }

    public static void DiceRolled(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        int die1 = reader.GetByte();
        int die2 = reader.GetByte();

        GameManager.Instance.OnDiceRolled(playerId, die1, die2);
    }

    public static void TurnPhaseChanged(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        TurnPhase phase = (TurnPhase)reader.GetByte();
        int phaseArgument = reader.GetInt();

        GameManager.Instance.OnTurnPhase(playerId, phase, phaseArgument);
    }

    public static void PropertyOwner(NetDataReader reader)
    {
        int tileIndex = reader.GetUShort();
        int ownerId = reader.GetInt();

        GameManager.Instance.OnPropertyOwner(tileIndex, ownerId);
    }

    public static void PlayerStatus(NetDataReader reader)
    {
        int playerId = reader.GetUShort();
        bool jailed = reader.GetBool();
        int jailTurns = reader.GetByte();
        int jailCards = reader.GetByte();
        bool bankrupt = reader.GetBool();

        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.jailed = jailed;
            player.jailTurns = jailTurns;
            player.jailCards = jailCards;
            player.bankrupt = bankrupt;
        }

        GameManager.Instance.OnPlayerStatus(playerId);
    }

    public static void GameMessage(NetDataReader reader)
    {
        string message = reader.GetString();
        GameManager.Instance.OnGameMessage(message);
    }

    public static void GameOver(NetDataReader reader)
    {
        int winnerId = reader.GetInt();
        GameManager.Instance.OnGameOver(winnerId);
    }
}