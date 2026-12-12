using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Dice")]
    [SerializeField] private Dice dicePrefab;
    [SerializeField] private Transform diceSpawn;
    [SerializeField] private float diceSpacing = 1.5f;
    [SerializeField] private float diceTimeout = 6f;

    [Header("Board")]
    [SerializeField] private BoardManager board;
    [SerializeField] private Finder finder;

    [Header("Tokens")]
    [Tooltip("One prefab per lobby token, in the same order as LobbyUIManager's token sprites.")]
    [SerializeField] private GameObject[] tokenPrefabs;
    [SerializeField] private float tokenHeight = 0.5f;
    [SerializeField] private float tokenSpread = 0.9f;

    public static readonly Color[] PlayerColors =
    {
        new Color(0.90f, 0.25f, 0.25f),
        new Color(0.25f, 0.50f, 0.95f),
        new Color(0.25f, 0.80f, 0.35f),
        new Color(0.95f, 0.80f, 0.20f),
        new Color(0.70f, 0.35f, 0.90f),
        new Color(0.95f, 0.55f, 0.20f),
    };

    public Player playerTurn;
    public bool InGame { get; private set; }
    public int CurrentTurnId { get; private set; } = -1;
    public TurnPhase CurrentPhase { get; private set; } = TurnPhase.None;
    public BoardManager Board => board;

    private readonly Dictionary<int, Movement> playerTokens = new Dictionary<int, Movement>();
    private readonly Queue<IEnumerator> animationQueue = new Queue<IEnumerator>();
    private readonly List<GameObject> activeDice = new List<GameObject>();
    private int[] propertyOwners = new int[0];
    private bool isQueueRunning;

    private GameUIManager GameUI => UIManager.Instance.GameUI;
    private int LocalPlayerId => NetworkManager.Instance.myId;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (board == null)
        {
            board = FindFirstObjectByType<BoardManager>();
        }
        if (finder == null)
        {
            finder = FindFirstObjectByType<Finder>();
        }
    }

    public void StartGame()
    {
        if (!NetworkManager.Instance.isHost || ServerGame.Current != null)
        {
            return;
        }

        if (board == null || board.TileCount == 0)
        {
            Debug.LogError("GameManager: no BoardManager / tiles, can't start.");
            return;
        }

        ServerGame.Current = new ServerGame(board);
        ServerGame.Current.Begin();
    }

    public void RollDice()
    {
        GameActions.Roll();
    }

    public void OnGameStarted()
    {
        ResetGame();
        InGame = true;

        propertyOwners = new int[board != null ? board.TileCount : 0];
        for (int i = 0; i < propertyOwners.Length; i++)
        {
            propertyOwners[i] = -1;
        }

        SpawnTokens();

        UIManager.Instance.SwitchUIState(UIState.Game);
        GameUI.RefreshGameUI();
        GameUI.HideControls();
    }

    public void PlayersTurn(int playerId)
    {
        QueueAnimation(RunAction(() =>
        {
            CurrentTurnId = playerId;
            PlayerManager.Instance.TryGetPlayer(playerId, out playerTurn);

            string name = playerTurn != null ? playerTurn.username : $"Player{playerId}";
            GameUI.ShowMessage(playerId == LocalPlayerId ? "Your turn!" : $"{name}'s turn", log: false);
            GameUI.SetTurn(playerId);
        }));
    }

    public void OnDiceRolled(int playerId, int d1, int d2)
    {
        QueueAnimation(AnimateDice(playerId, d1, d2));
    }

    public void OnMovePlayer(int playerId, int cell, MoveMode mode)
    {
        QueueAnimation(AnimateMovement(playerId, cell, mode));
    }

    public void OnMoneyChanged(int playerId, int money)
    {
        QueueAnimation(RunAction(() => GameUI.UpdateMoney(playerId, money)));
    }

    public void OnPropertyOwner(int tileIndex, int ownerId)
    {
        if (tileIndex < 0 || tileIndex >= propertyOwners.Length)
        {
            return;
        }
        propertyOwners[tileIndex] = ownerId;

        QueueAnimation(RunAction(() =>
        {
            Color? color = ownerId >= 0 ? ColorFor(ownerId) : (Color?)null;
            board.GetTile(tileIndex).SetOwnerColor(color);
        }));
    }

    public void OnPlayerStatus(int playerId)
    {
        QueueAnimation(RunAction(() =>
        {
            if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
            {
                GameUI.UpdatePlayerStatus(player);
                if (player.bankrupt && playerTokens.TryGetValue(playerId, out Movement token) && token != null)
                {
                    token.gameObject.SetActive(false);
                }
            }
        }));
    }

    public void OnGameMessage(string text)
    {
        QueueAnimation(RunAction(() => GameUI.ShowMessage(text)));
    }

    public void OnTurnPhase(int playerId, TurnPhase phase, int arg)
    {
        QueueAnimation(RunAction(() => UpdateTurnControls(playerId, phase, arg)));
    }

    public void OnGameOver(int winnerId)
    {
        QueueAnimation(RunAction(() =>
        {
            CurrentPhase = TurnPhase.None;
            GameUI.HideControls();

            string text = "Game over!";

            if (winnerId == LocalPlayerId && winnerId >= 0)
            {
                text = "You win!";
            }
            else if (winnerId >= 0 && PlayerManager.Instance.TryGetPlayer(winnerId, out Player winner))
            {
                text = $"{winner.username} wins!";
            }

            GameUI.ShowGameOver(text);
        }));
    }

    public void OnPlayerRemoved(int playerId)
    {
        if (playerTokens.TryGetValue(playerId, out Movement token) && token != null)
        {
            Destroy(token.gameObject);
        }
        playerTokens.Remove(playerId);

        if (InGame)
        {
            GameUI.RefreshGameUI();
        }
    }

    public void ResetGame()
    {
        StopAllCoroutines();
        animationQueue.Clear();
        isQueueRunning = false;

        foreach (var token in playerTokens.Values)
        {
            if (token != null)
            {
                Destroy(token.gameObject);
            }
        }
        playerTokens.Clear();

        ClearDice();

        if (board != null)
        {
            board.ClearAllHighlights();
            foreach (var tile in board.BoardTiles)
            {
                if (tile != null)
                {
                    tile.SetOwnerColor(null);
                }
            }
        }

        if (finder != null)
        {
            finder.Cancel();
        }

        InGame = false;
        CurrentTurnId = -1;
        CurrentPhase = TurnPhase.None;
        playerTurn = null;
    }

    private void UpdateTurnControls(int playerId, TurnPhase phase, int tileIndex)
    {
        CurrentTurnId = playerId;
        CurrentPhase = phase;

        GameUI.HideControls();
        if (finder != null)
        {
            finder.Cancel();
        }
        board.ClearAllHighlights();

        if (playerId != LocalPlayerId)
        {
            return;
        }

        PlayerManager.Instance.TryGetPlayer(LocalPlayerId, out Player localPlayer);

        switch (phase)
        {
            case TurnPhase.Roll:
                GameUI.ShowRoll();
                break;

            case TurnPhase.BuyDecision:
                BoardTile tile = board.GetTile(tileIndex);
                GameUI.ShowBuy(tile.DisplayName, tile.Price, localPlayer != null && localPlayer.money >= tile.Price);
                break;

            case TurnPhase.EndTurn:
                GameUI.ShowEndTurn();
                break;

            case TurnPhase.Jail:
                bool canPay = localPlayer != null && localPlayer.money >= ServerGame.JailFine;
                bool hasJailCard = localPlayer != null && localPlayer.jailCards > 0;
                int jailTurns = localPlayer != null ? localPlayer.jailTurns : 0;

                GameUI.ShowJail(canPay, hasJailCard, jailTurns);
                break;

            case TurnPhase.Finder:
                GameUI.ShowMessage("Click any tile to travel there.", log: false);
                if (finder != null && localPlayer != null)
                {
                    int currentCell = localPlayer.currentCell;
                    finder.Activate(board,
                        i => i != currentCell && board.GetTile(i).Type != TileType.Finder,
                        GameActions.FinderSelect);
                }
                break;
        }
    }

    private void ClearDice()
    {
        foreach (GameObject die in activeDice)
        {
            if (die != null)
            {
                Destroy(die);
            }
        }

        activeDice.Clear();
    }

    private IEnumerator AnimateDice(int playerId, int die1, int die2)
    {
        string name = PlayerManager.Instance.TryGetPlayer(playerId, out Player player) ? player.username : $"Player{playerId}";
        GameUI.ShowMessage($"{name} is rolling...", log: false);

        ClearDice();

        if (dicePrefab != null && diceSpawn != null)
        {
            Vector3 diceOffset = diceSpawn.right * (diceSpacing * 0.5f);
            Dice firstDie = Instantiate(dicePrefab, diceSpawn.position - diceOffset, Quaternion.identity);
            Dice secondDie = Instantiate(dicePrefab, diceSpawn.position + diceOffset, Quaternion.identity);
            activeDice.Add(firstDie.gameObject);
            activeDice.Add(secondDie.gameObject);

            firstDie.showDebug = false;
            secondDie.showDebug = false;
            firstDie.RollToNumber(die1);
            secondDie.RollToNumber(die2);

            float elapsed = 0f;
            while (elapsed < diceTimeout &&
                   firstDie != null && secondDie != null &&
                   (firstDie.IsRolling() || secondDie.IsRolling()))
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        string doublesText = die1 == die2 ? " (doubles!)" : "";
        GameUI.ShowMessage($"{name} rolled {die1} + {die2} = {die1 + die2}{doublesText}");
        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator AnimateMovement(int playerId, int cell, MoveMode mode)
    {
        if (!playerTokens.TryGetValue(playerId, out Movement token) || token == null)
        {
            yield break;
        }

        switch (mode)
        {
            case MoveMode.Walk:
                yield return token.WalkTo(cell, false);
                break;
            case MoveMode.WalkBack:
                yield return token.WalkTo(cell, true);
                break;
            case MoveMode.Jump:
                yield return token.JumpTo(cell);
                break;
        }
    }

    private void SpawnTokens()
    {
        if (board == null || board.TileCount == 0)
        {
            return;
        }

        List<Player> players = PlayerManager.Instance.players;

        for (int i = 0; i < players.Count; i++)
        {
            Player player = players[i];

            GameObject tokenObject;
            int tokenId = player.tokenID;
            bool hasPrefab = tokenPrefabs != null &&
                             tokenId >= 0 &&
                             tokenId < tokenPrefabs.Length &&
                             tokenPrefabs[tokenId] != null;

            if (hasPrefab)
            {
                tokenObject = Instantiate(tokenPrefabs[tokenId]);
            }
            else
            {
                tokenObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                tokenObject.transform.localScale = Vector3.one * 0.6f;
                tokenObject.GetComponent<Renderer>().material.color = ColorFor(player.id);
            }

            tokenObject.name = $"Token - {player.username}";

            foreach (Rigidbody rigidbody in tokenObject.GetComponentsInChildren<Rigidbody>())
            {
                rigidbody.isKinematic = true;
            }
            foreach (Collider collider in tokenObject.GetComponentsInChildren<Collider>())
            {
                collider.enabled = false;
            }

            Movement movement = tokenObject.GetComponent<Movement>();
            if (movement == null)
            {
                movement = tokenObject.AddComponent<Movement>();
            }

            float angle = i * Mathf.PI * 2f / Mathf.Max(1, players.Count);
            Vector3 offset = players.Count > 1
                ? new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * tokenSpread
                : Vector3.zero;

            movement.Init(board, player.id, player.currentCell, offset, tokenHeight);
            playerTokens[player.id] = movement;
        }
    }

    public Color ColorFor(int playerId)
    {
        return PlayerColors[((playerId % PlayerColors.Length) + PlayerColors.Length) % PlayerColors.Length];
    }

    private void QueueAnimation(IEnumerator routine)
    {
        animationQueue.Enqueue(routine);
        if (!isQueueRunning)
        {
            StartCoroutine(ProcessAnimations());
        }
    }

    private IEnumerator ProcessAnimations()
    {
        isQueueRunning = true;
        while (animationQueue.Count > 0)
        {
            yield return StartCoroutine(animationQueue.Dequeue());
        }
        isQueueRunning = false;
    }

    private static IEnumerator RunAction(Action action)
    {
        action();
        yield break;
    }
}
