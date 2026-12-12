public enum ClientPacketId : ushort
{
    Ready,
    Username,
    Roll,
    SelectToken,

    BuyDecision,
    EndTurn,
    PayJail,
    UseJailCard,
    FinderSelect
}

public enum ServerPacketId : ushort
{
    Id,

    PlayerJoined,
    PlayerLeft,

    PlayerReady,
    StartGame,
    PlayerTurn,

    MovePlayer,
    UpdateMoney,

    PlayerTokenSelected,

    DiceRolled,
    TurnPhase,
    PropertyOwner,
    PlayerStatus,
    GameMessage,
    GameOver
}
