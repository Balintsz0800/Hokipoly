// Shared gameplay enums used by both the server logic and the client UI.

public enum TurnPhase : byte
{
    None,         // nobody can act (animations / game over)
    Roll,         // current player may roll
    BuyDecision,  // current player decides whether to buy the tile they landed on
    EndTurn,      // current player must press End Turn
    Jail,         // current player is in jail: pay, use card, or roll for doubles
    Finder        // current player picks any tile to travel to
}

public enum MoveMode : byte
{
    Walk,      // step forward tile by tile
    WalkBack,  // step backwards tile by tile
    Jump       // go straight to the target (jail, Finder)
}
