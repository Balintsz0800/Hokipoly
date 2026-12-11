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

            bool isLocalPlayer = player.id == NetworkManager.Instance.myId;
            lobbyPlayerUIElement.SetupReadyBtn(this, isLocalPlayer);
            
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

    public void PlayerReady(int playerId, bool player_ready)
    {
        if (PlayerManager.Instance.TryGetPlayer(playerId, out Player player))
        {
            player.ready = player_ready;
        }
        
        LobbyPlayerUIElement element = lobbyPlayerUIElements.Find(el => el.id == playerId);

        if (element != null)
        {
            element.SetReadyText(player_ready);
        }

        if (playerId == NetworkManager.Instance.myId)
        {
            ready = player_ready;
            RefreshTokenButtons();
        }

        if (NetworkManager.Instance.isHost)
        {
            startButton.SetActive(EveryoneReady());
        }
    }

    public void ToggleReady()
    {
        if (!PlayerManager.Instance.TryGetPlayer(NetworkManager.Instance.myId, out Player player))
        {
            return;
        }
        
        Debug.Log("Togled");

        if (!player.ready && player.tokenID < 0)
        {
            return;
        }

        bool newReadyState = !player.ready;
        
        player.ready = newReadyState;

        ready = newReadyState;
        
        LobbyPlayerUIElement element = lobbyPlayerUIElements.Find(el => el.id == NetworkManager.Instance.myId);

        if (element != null)
        {
            element.SetReadyText(newReadyState);
        }
        
        if (NetworkManager.Instance.isHost)
        {
            ServerSend.PlayerReady(NetworkManager.Instance.myId, newReadyState);
        }
        else
        {
            ClientSend.Ready();
        }
    }

    public bool EveryoneReady()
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
