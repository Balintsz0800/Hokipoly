using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIManager : MonoBehaviour
{
    public List<LobbyPlayerUIElement> lobbyPlayerUIElements = new List<LobbyPlayerUIElement>();

    public Transform lobbyPlayersHolder;
    public GameObject lobbyPlayerPrefab;

    public GameObject readyButton;
    public GameObject unreadyButton;
    public GameObject startButton;

    public bool ready;
    
    [SerializeField] private Button[] tokenButtons;
    [SerializeField] private Sprite[]  tokenSprites;
    public int TokenCount => tokenSprites.Length;

    private void Start()
    {
        SetupTokenButtons();
        RefreshLobbyUI();
    }

    private void SetupTokenButtons()
    {
        for (int i = 0; i < tokenSprites.Length; i++)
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
            ServerHandle.SelectToken(NetworkManager.Instance.myId, tokenId);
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
            
            lobbyPlayerUIElement.SetPlayerNameText(player.username);
            lobbyPlayerUIElement.SetReadyText(player.ready);
            
            int displayedTokenID = player.tokenID == -1  ? 0 : player.tokenID;
            lobbyPlayerUIElement.SetTokenImg(GetTokenSprite(displayedTokenID));
            
            lobbyPlayerUIElements.Add(lobbyPlayerUIElement);
        }
    }

    public void RefreshLobbyUI()
    {
        BuildLobbyUI();
        RefreshTokenButtons();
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

    public void PlayerReady(int playerId, bool ready)
    {
        LobbyPlayerUIElement element = lobbyPlayerUIElements.Find(x => x.id == playerId);
        if (element != null) element.SetReadyText(ready);
        
        if (playerId == NetworkManager.Instance.myId)
            this.ready = ready;

        if (NetworkManager.Instance.isHost)
        {
            startButton.gameObject.SetActive(EveryoneReady());
        }
    }

    public void ToggleReady()
    {
        if (NetworkManager.Instance.isHost)
        {
            if (PlayerManager.Instance.TryGetPlayer(NetworkManager.Instance.myId, out Player player))
            {
                player.ready = !player.ready;
                PlayerReady(NetworkManager.Instance.myId, player.ready);
                ServerSend.PlayerReady(NetworkManager.Instance.myId, player.ready);
            }
        }
        else
        {
            ClientSend.Ready();
            ready = !ready;
        }
        
        if (ready)
        {
            readyButton.SetActive(false);
            unreadyButton.SetActive(true);
        }
        else
        {
            readyButton.SetActive(true);
            unreadyButton.SetActive(false);
        }
        
        
    }

    public bool EveryoneReady()
    {
        int playerCount = PlayerManager.Instance.players.Count;
        int readyPlayerCount = 0;
        
        foreach (Player player in PlayerManager.Instance.players)
        {
            if(player.ready) readyPlayerCount++;
        }

        if (readyPlayerCount == playerCount) return true;

        return false;
    }

    public void StartGame()
    {
        GameManager.Instance.StartGame();
    }
}
