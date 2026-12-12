using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIManager : MonoBehaviour
{
    public List<LobbyPlayerUIElement> lobbyPlayerUIElements = new List<LobbyPlayerUIElement>();

    public Transform lobbyPlayersHolder;
    public GameObject lobbyPlayerPrefab;

    public GameObject startButton;

    [SerializeField] private Button[] tokenButtons;
    [SerializeField] private Sprite[]  tokenSprites;
    public int TokenCount => tokenSprites.Length;
    
    public bool ready;

    private void Start()
    {
        SetupTokenButtons();
        RefreshLobbyUI();
    }

    private void SetupTokenButtons()
    {
        int count = Mathf.Min(tokenSprites.Length, tokenButtons.Length);

        for (int i = 0; i < count; i++)
        {
            int tokenId = i;

            if (tokenButtons[i] == null)
            {
                continue;
            }

            tokenButtons[i].onClick.AddListener(() => SelectToken(tokenId));
        }
    }

    public Sprite GetTokenSprite(int tokenId)
    {
        if (tokenId < 0 || tokenId >= TokenCount)
        {
            return null;
        }

        return tokenSprites[tokenId];
    }

    private void SelectToken(int tokenId)
    {
        if (NetworkManager.Instance.isHost)
        {
            ServerHandle.SelectToken(NetworkManager.Instance.myId, tokenId); // now matches (playerID, tokenID)
        }
        else
        {
            ClientSend.SelectToken(tokenId);
        }
    }

    private void BuildLobbyUI()
    {
        lobbyPlayerUIElements.Clear();
        for (int i = 0; i < lobbyPlayersHolder.childCount; i++)
        {
            Destroy(lobbyPlayersHolder.GetChild(i).gameObject);
        }

        foreach (Player player in PlayerManager.Instance.players)
        {
            LobbyPlayerUIElement lobbyPlayerUIElement = Instantiate(lobbyPlayerPrefab, lobbyPlayersHolder).GetComponent<LobbyPlayerUIElement>();

            lobbyPlayerUIElement.id = player.id;

            bool isLocalPlayer = player.id == NetworkManager.Instance.myId;
            lobbyPlayerUIElement.SetupReadyBtn(this, isLocalPlayer);
            
            lobbyPlayerUIElement.SetPlayerNameText(player.username);
            lobbyPlayerUIElement.SetReadyText(player.ready);
            lobbyPlayerUIElement.SetTokenImg(GetTokenSprite(player.tokenID));
            lobbyPlayerUIElements.Add(lobbyPlayerUIElement);
        }
    }

    public void RefreshLobbyUI()
    {
        BuildLobbyUI();
        RefreshTokenButtons();
        RefreshStartButton();
    }

    private void RefreshStartButton()
    {
        if (startButton != null)
        {
            startButton.SetActive(NetworkManager.Instance.isHost && EveryoneReady());
        }
    }

    private void RefreshTokenButtons()
    {
        for (int i = 0; i < tokenButtons.Length; i++)
        {
            if (tokenButtons[i] == null)
            {
                continue;
            }

            bool isTaken = PlayerManager.Instance.IsTokenTaken(i, NetworkManager.Instance.myId);

            bool isReady = PlayerManager.Instance.TryGetPlayer(NetworkManager.Instance.myId, out Player player) && player.ready;

            tokenButtons[i].interactable = !isTaken && !isReady;
        }
    }

    public void PlayerReady(int playerId, bool playerReady)
    {
        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.ready = playerReady;
        }

        LobbyPlayerUIElement element = lobbyPlayerUIElements.Find(el => el.id == playerId);

        if (element != null)
        {
            element.SetReadyText(playerReady);
        }

        if (playerId == NetworkManager.Instance.myId)
        {
            RefreshTokenButtons();
        }

        RefreshStartButton();
    }

    public void ToggleReady()
    {
        if (!PlayerManager.Instance.TryGetPlayer(NetworkManager.Instance.myId, out Player player))
        {
            return;
        }
        
        Debug.Log("Toggled");
        Debug.Log("Player token ID: " + player.tokenID);

        if (player.tokenID < 0 || player.tokenID >= TokenCount)
        {
            return;
        }

        if (NetworkManager.Instance.isHost)
        {
            Debug.Log("host");
            ServerHandle.ToggleReady(NetworkManager.Instance.myId);
        }
        else
        {
            Debug.Log("client");
            ClientSend.Ready();
        }
    }

    private bool EveryoneReady()
    {
        int playerCount = PlayerManager.Instance.players.Count;

        if (playerCount == 0)
        {
            return false;
        }

        HashSet<int> selectedTokens = new HashSet<int>();

        foreach (Player player in PlayerManager.Instance.players)
        {
            if (!player.ready || player.tokenID < 0 || player.tokenID >= TokenCount)
            {
                return false;
            }

            if (!selectedTokens.Add(player.tokenID))
            {
                return false;
            }
        }

        return true;
    }

    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }
}