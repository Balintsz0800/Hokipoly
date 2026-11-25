public enum ClientPacketId : ushort
{
    Ready,
    Username,
    Roll,
    SelectToken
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
    
    PlayerTokenSelected
}