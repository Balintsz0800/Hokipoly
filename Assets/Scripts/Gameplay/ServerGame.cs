using System;
using System.Collections.Generic;
using UnityEngine;

public class ServerGame
{
    public static ServerGame Current;

    public const int StartingMoney = 1500;
    public const int GoReward = 200;
    public const int JailFine = 50;
    public const int MaxJailTurns = 3;

    private readonly BoardManager board;
    private readonly System.Random random = new System.Random();
    private readonly List<int> turnOrder = new List<int>();
    private readonly int[] propertyOwners;
    private readonly List<Card> deck = new List<Card>();

    private int nextCardIndex;
    private int currentTurnIndex;
    private TurnPhase phase = TurnPhase.None;
    private int selectedTileIndex = -1;
    private bool canRollAgain;
    private bool gameOver;

    private class Card
    {
        public string Text;
        public Action<Player> Apply;

        public Card(string text, Action<Player> apply)
        {
            Text = text;
            Apply = apply;
        }
    }

    public ServerGame(BoardManager board)
    {
        this.board = board;
        propertyOwners = new int[board.TileCount];
        for (int i = 0; i < propertyOwners.Length; i++)
        {
            propertyOwners[i] = -1;
        }
        CreateDeck();
    }

    private int CurrentPlayerId => turnOrder.Count > 0 ? turnOrder[currentTurnIndex] : -1;

    private static Player GetPlayer(int id)
    {
        if (PlayerManager.Instance.TryGetPlayer(id, out Player player))
        {
            return player;
        }

        return null;
    }

    private static bool IsActivePlayer(int id)
    {
        Player player = GetPlayer(id);
        return player != null && !player.bankrupt;
    }

    public void Begin()
    {
        turnOrder.Clear();
        foreach (Player player in PlayerManager.Instance.players)
        {
            player.money = StartingMoney;
            player.currentCell = 0;
            player.jailed = false;
            player.jailTurns = 0;
            player.jailCards = 0;
            player.bankrupt = false;
            player.doublesCount = 0;
            turnOrder.Add(player.id);
        }
        for (int i = turnOrder.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            int temp = turnOrder[i];
            turnOrder[i] = turnOrder[j];
            turnOrder[j] = temp;
        }

        ServerSend.StartGame();

        foreach (Player player in PlayerManager.Instance.players)
        {
            ServerSend.UpdateMoney(player.id, player.money);
            ServerSend.PlayerStatus(player);
        }

        currentTurnIndex = 0;
        SendMessage($"{GetPlayerName(CurrentPlayerId)} goes first!");
        BeginTurn();
    }

    private void BeginTurn()
    {
        Player player = GetPlayer(CurrentPlayerId);
        player.doublesCount = 0;
        canRollAgain = false;

        ServerSend.PlayerTurn(player.id);
        SetPhase(player.jailed ? TurnPhase.Jail : TurnPhase.Roll);
    }

    private void SetPhase(TurnPhase newPhase, int tileIndex = -1)
    {
        phase = newPhase;
        selectedTileIndex = tileIndex;
        ServerSend.SendTurnPhase(CurrentPlayerId, newPhase, tileIndex);
    }

    private bool CanAct(int playerId, params TurnPhase[] allowedPhases)
    {
        if (gameOver || playerId != CurrentPlayerId)
        {
            return false;
        }
        return Array.IndexOf(allowedPhases, phase) >= 0;
    }

    private void FinishAction()
    {
        if (CheckWinner())
        {
            return;
        }

        Player player = GetPlayer(CurrentPlayerId);
        if (player == null || player.bankrupt)
        {
            NextTurn();
            return;
        }

        if (canRollAgain && !player.jailed)
        {
            SendMessage($"{player.username} rolled doubles and goes again!");
            SetPhase(TurnPhase.Roll);
        }
        else
        {
            SetPhase(TurnPhase.EndTurn);
        }
    }

    private void NextTurn()
    {
        if (CheckWinner())
        {
            return;
        }

        for (int i = 0; i < turnOrder.Count; i++)
        {
            currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
            if (IsActivePlayer(CurrentPlayerId))
            {
                break;
            }
        }

        BeginTurn();
    }

    private bool CheckWinner()
    {
        if (gameOver)
        {
            return true;
        }

        List<int> activePlayers = turnOrder.FindAll(IsActivePlayer);

        if (turnOrder.Count > 1 && activePlayers.Count <= 1)
        {
            gameOver = true;
            phase = TurnPhase.None;
            int winner = activePlayers.Count == 1 ? activePlayers[0] : -1;
            SendMessage(winner >= 0 ? $"{GetPlayerName(winner)} wins Hokipoly!" : "Everybody went bankrupt!");
            ServerSend.GameOver(winner);
            return true;
        }

        if (turnOrder.Count == 1 && activePlayers.Count == 0)
        {
            gameOver = true;
            phase = TurnPhase.None;
            ServerSend.GameOver(-1);
            return true;
        }

        return false;
    }

    public void OnRoll(int playerId)
    {
        if (!CanAct(playerId, TurnPhase.Roll, TurnPhase.Jail))
        {
            return;
        }

        Player player = GetPlayer(playerId);
        int die1 = random.Next(1, 7);
        int die2 = random.Next(1, 7);
        bool rolledDoubles = die1 == die2;
        int totalSteps = die1 + die2;

        phase = TurnPhase.None;
        ServerSend.DiceRolled(playerId, die1, die2);

        if (player.jailed)
        {
            if (!RollInJail(player, rolledDoubles, totalSteps))
            {
                return;
            }
        }
        else
        {
            if (rolledDoubles)
            {
                player.doublesCount++;
            }

            if (rolledDoubles && player.doublesCount >= 3)
            {
                SendMessage($"{player.username} rolled doubles three times in a row. Go to jail!");
                SendToJail(player);
                FinishAction();
                return;
            }

            canRollAgain = rolledDoubles;
            MoveSteps(player, totalSteps);
        }

        if (phase == TurnPhase.None)
        {
            FinishAction();
        }
    }

    private bool RollInJail(Player player, bool rolledDoubles, int steps)
    {
        canRollAgain = false;

        if (rolledDoubles)
        {
            ReleaseFromJail(player);
            SendMessage($"{player.username} rolled doubles and escaped jail!");
            MoveSteps(player, steps);
            return true;
        }

        player.jailTurns++;

        if (player.jailTurns < MaxJailTurns)
        {
            SendMessage($"{player.username} stays in jail (try {player.jailTurns}/{MaxJailTurns}).");
            ServerSend.PlayerStatus(player);
            SetPhase(TurnPhase.EndTurn);
            return false;
        }

        SendMessage($"{player.username} failed to roll doubles {MaxJailTurns} times and pays H {JailFine}.");

        if (!PayMoney(player, -1, JailFine))
        {
            FinishAction();
            return false;
        }

        ReleaseFromJail(player);
        MoveSteps(player, steps);
        return true;
    }

    public void OnBuyDecision(int playerId, bool buy)
    {
        if (!CanAct(playerId, TurnPhase.BuyDecision))
        {
            return;
        }

        Player player = GetPlayer(playerId);
        int tileIndex = selectedTileIndex;
        BoardTile tile = board.GetTile(tileIndex);
        phase = TurnPhase.None;

        if (!buy)
        {
            SendMessage($"{player.username} passed on {tile.DisplayName}.");
        }
        else if (propertyOwners[tileIndex] != -1 || player.money < tile.Price)
        {
            SendMessage($"{player.username} can't buy {tile.DisplayName}.");
        }
        else
        {
            player.money -= tile.Price;
            ServerSend.UpdateMoney(player.id, player.money);
            SetPropertyOwner(tileIndex, player.id);
            SendMessage($"{player.username} bought {tile.DisplayName} for H {tile.Price}.");
        }

        FinishAction();
    }

    public void OnEndTurn(int playerId)
    {
        if (!CanAct(playerId, TurnPhase.EndTurn))
        {
            return;
        }
        NextTurn();
    }

    public void OnPayJail(int playerId)
    {
        if (!CanAct(playerId, TurnPhase.Jail))
        {
            return;
        }

        Player player = GetPlayer(playerId);
        if (player.money < JailFine)
        {
            SendMessage($"{player.username} can't afford the H {JailFine} fine.");
            return;
        }

        player.money -= JailFine;
        ServerSend.UpdateMoney(player.id, player.money);
        ReleaseFromJail(player);
        SendMessage($"{player.username} paid H {JailFine} and left jail.");
        SetPhase(TurnPhase.Roll);
    }

    public void OnUseJailCard(int playerId)
    {
        if (!CanAct(playerId, TurnPhase.Jail))
        {
            return;
        }

        Player player = GetPlayer(playerId);
        if (player.jailCards <= 0)
        {
            return;
        }

        player.jailCards--;
        ReleaseFromJail(player);
        SendMessage($"{player.username} used a Get Out of Jail Free card.");
        SetPhase(TurnPhase.Roll);
    }

    public void OnFinderSelect(int playerId, int tileIndex)
    {
        if (!CanAct(playerId, TurnPhase.Finder))
        {
            return;
        }

        Player player = GetPlayer(playerId);
        if (tileIndex < 0 || tileIndex >= board.TileCount || tileIndex == player.currentCell)
        {
            return;
        }
        if (board.GetTile(tileIndex).Type == TileType.Finder)
        {
            return;
        }

        phase = TurnPhase.None;
        SendMessage($"{player.username} used the Finder to travel to {board.GetTile(tileIndex).DisplayName}.");
        MoveTo(player, tileIndex, MoveMode.Jump, collectStartReward: false);
        ResolveTile(player);

        if (phase == TurnPhase.None)
        {
            FinishAction();
        }
    }

    public void OnPlayerLeft(int playerId)
    {
        if (gameOver)
        {
            return;
        }

        Player player = GetPlayer(playerId);
        if (player == null || player.bankrupt)
        {
            return;
        }

        bool wasCurrentPlayer = playerId == CurrentPlayerId;
        DeclareBankruptcy(player, -1, $"{player.username} left the game.");

        if (CheckWinner())
        {
            return;
        }
        if (wasCurrentPlayer)
        {
            NextTurn();
        }
    }

    private void MoveSteps(Player player, int steps)
    {
        int tileCount = board.TileCount;
        int previousCell = player.currentCell;
        int nextCell = ((previousCell + steps) % tileCount + tileCount) % tileCount;
        bool passedStart = steps > 0 && previousCell + steps >= tileCount;

        player.currentCell = nextCell;
        ServerSend.MovePlayer(player.id, nextCell, steps >= 0 ? MoveMode.Walk : MoveMode.WalkBack);

        if (passedStart)
        {
            CollectStartReward(player);
        }
        ResolveTile(player);
    }

    private void MoveTo(Player player, int target, MoveMode mode, bool collectStartReward)
    {
        int previousCell = player.currentCell;
        player.currentCell = target;
        ServerSend.MovePlayer(player.id, target, mode);

        if (collectStartReward && target < previousCell)
        {
            CollectStartReward(player);
        }
    }

    private void CollectStartReward(Player player)
    {
        GiveMoney(player, GoReward);
        SendMessage($"{player.username} passed Start and collected H {GoReward}.");
    }

    private void ResolveTile(Player player)
    {
        if (player.bankrupt)
        {
            return;
        }

        int index = player.currentCell;
        BoardTile tile = board.GetTile(index);

        switch (tile.Type)
        {
            case TileType.Buyable:
            case TileType.Purchased:
                ResolveProperty(player, index, tile);
                break;

            case TileType.Tax:
                SendMessage($"{player.username} pays {tile.DisplayName}: H {tile.TaxAmount}.");
                PayMoney(player, -1, tile.TaxAmount);
                break;

            case TileType.Card:
                DrawCard(player);
                break;

            case TileType.GoToJail:
                SendMessage($"{player.username} goes to jail!");
                SendToJail(player);
                break;

            case TileType.Prison:
                if (!player.jailed)
                {
                    SendMessage($"{player.username} is just visiting jail.");
                }
                break;

            case TileType.Bank:
                SendMessage($"{player.username} takes a break at the Bank.");
                break;

            case TileType.Finder:
                SendMessage($"{player.username} landed on the Finder and picks a tile to travel to.");
                SetPhase(TurnPhase.Finder);
                break;
        }
    }

    private void ResolveProperty(Player player, int index, BoardTile tile)
    {
        if (!tile.IsProperty)
        {
            return;
        }

        int owner = propertyOwners[index];

        if (owner == -1)
        {
            if (player.money >= tile.Price)
            {
                SetPhase(TurnPhase.BuyDecision, index);
            }
            else
            {
                SendMessage($"{player.username} can't afford {tile.DisplayName} (H {tile.Price}).");
            }
            return;
        }

        if (owner == player.id)
        {
            return;
        }

        if (!IsActivePlayer(owner))
        {
            SetPropertyOwner(index, -1);
            return;
        }

        int rent = GetRent(index);
        SendMessage($"{player.username} pays H {rent} rent to {GetPlayerName(owner)} for {tile.DisplayName}.");
        PayMoney(player, owner, rent);
    }

    private int GetRent(int index)
    {
        BoardTile tile = board.GetTile(index);
        int owner = propertyOwners[index];
        int colorGroup = tile.ColorGroup;

        if (colorGroup < 0)
        {
            return tile.Rent;
        }

        for (int i = 0; i < board.TileCount; i++)
        {
            if (board.GetTile(i).ColorGroup == colorGroup && propertyOwners[i] != owner)
            {
                return tile.Rent;
            }
        }

        return tile.Rent * 2;
    }

    private void SendToJail(Player player)
    {
        int jailIndex = board.FindFirst(TileType.Prison);
        if (jailIndex < 0)
        {
            jailIndex = 0;
        }

        player.jailed = true;
        player.jailTurns = 0;
        player.doublesCount = 0;
        canRollAgain = false;

        MoveTo(player, jailIndex, MoveMode.Jump, collectStartReward: false);
        ServerSend.PlayerStatus(player);
    }

    private void ReleaseFromJail(Player player)
    {
        player.jailed = false;
        player.jailTurns = 0;
        ServerSend.PlayerStatus(player);
    }

    private void GiveMoney(Player player, int amount)
    {
        player.money += amount;
        ServerSend.UpdateMoney(player.id, player.money);
    }

    private bool PayMoney(Player payer, int recipientId, int amount)
    {
        if (amount <= 0 || payer.bankrupt)
        {
            return !payer.bankrupt;
        }

        Player recipient = recipientId >= 0 && IsActivePlayer(recipientId) ? GetPlayer(recipientId) : null;

        if (payer.money >= amount)
        {
            payer.money -= amount;
            ServerSend.UpdateMoney(payer.id, payer.money);

            if (recipient != null)
            {
                GiveMoney(recipient, amount);
            }
            return true;
        }

        if (recipient != null && payer.money > 0)
        {
            GiveMoney(recipient, payer.money);
        }
        DeclareBankruptcy(payer, recipient != null ? recipient.id : -1, $"{payer.username} can't pay H {amount} and is bankrupt!");
        return false;
    }

    private void DeclareBankruptcy(Player player, int creditorId, string message)
    {
        player.bankrupt = true;
        player.jailed = false;
        player.money = 0;
        ServerSend.UpdateMoney(player.id, 0);

        int newOwner = creditorId >= 0 && IsActivePlayer(creditorId) ? creditorId : -1;
        for (int i = 0; i < propertyOwners.Length; i++)
        {
            if (propertyOwners[i] == player.id)
            {
                SetPropertyOwner(i, newOwner);
            }
        }

        SendMessage(message);
        ServerSend.PlayerStatus(player);
    }

    private void SetPropertyOwner(int tileIndex, int ownerId)
    {
        propertyOwners[tileIndex] = ownerId;
        ServerSend.PropertyOwner(tileIndex, ownerId);
    }

    private void CreateDeck()
    {
        deck.Clear();

        deck.Add(new Card("Advance to Start.", player =>
        {
            MoveTo(player, 0, MoveMode.Walk, collectStartReward: true);
            ResolveTile(player);
        }));
        deck.Add(new Card("Go directly to jail. Do not pass Start.", SendToJail));
        deck.Add(new Card("Get Out of Jail Free. Keep this card until you need it.", player =>
        {
            player.jailCards++;
            ServerSend.PlayerStatus(player);
        }));
        deck.Add(new Card("Bank error in your favour. Collect H 200.", player => GiveMoney(player, 200)));
        deck.Add(new Card("Doctor's fee. Pay H 50.", player => PayMoney(player, -1, 50)));
        deck.Add(new Card("Your Grimace shake went viral. Collect H 100.", player => GiveMoney(player, 100)));
        deck.Add(new Card("Speeding fine. Pay H 15.", player => PayMoney(player, -1, 15)));
        deck.Add(new Card("Go back 3 spaces.", player => MoveSteps(player, -3)));
        deck.Add(new Card("Concert tickets refunded. Collect H 50.", player => GiveMoney(player, 50)));
        deck.Add(new Card("School fees. Pay H 100.", player => PayMoney(player, -1, 100)));
        deck.Add(new Card("It's your birthday! Collect H 10 from every player.", player =>
        {
            foreach (int id in turnOrder)
            {
                if (id != player.id && IsActivePlayer(id))
                {
                    PayMoney(GetPlayer(id), player.id, 10);
                }
            }
        }));
        deck.Add(new Card("You've been elected chairman. Pay every player H 50.", player =>
        {
            foreach (int id in turnOrder)
            {
                if (id != player.id && IsActivePlayer(id) && !PayMoney(player, id, 50))
                {
                    break;
                }
            }
        }));
        deck.Add(new Card("Take a trip to the Bank.", player =>
        {
            int bankIndex = board.FindFirst(TileType.Bank);
            if (bankIndex < 0)
            {
                return;
            }
            MoveTo(player, bankIndex, MoveMode.Walk, collectStartReward: true);
            ResolveTile(player);
        }));

        ShuffleDeck();
    }

    private void ShuffleDeck()
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            Card temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }
        nextCardIndex = 0;
    }

    private void DrawCard(Player player)
    {
        if (nextCardIndex >= deck.Count)
        {
            ShuffleDeck();
        }

        Card card = deck[nextCardIndex++];
        SendMessage($"{player.username} drew a card: {card.Text}");
        card.Apply(player);
    }

    private static string GetPlayerName(int id) => GetPlayer(id)?.username ?? $"Player{id}";

    private static void SendMessage(string text)
    {
        Debug.Log("[Game] " + text);
        ServerSend.GameMessage(text);
    }
}
