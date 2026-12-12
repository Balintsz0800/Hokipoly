using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class NetworkManager : MonoBehaviour
{
    public Client Client;
    public Server Server;

    public bool isHost;
    public int myId;
    
    public bool gameStarted;
    
    public static NetworkManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Client?.Update();
        Server?.Update();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && Client != null)
        {
            ClientSend.Roll();
        } 
    }

    public void Connect(string ip)
    {
        Client = new Client(ip, 6700)
        {
            OnConnectedEvent = OnClientConnected
        };
    }

    public void Host()
    {
        Server = new Server(6700);
        isHost = true;
        global::Client.RegisterPackets();
        OnServerStarted();
    }

    public void Disconnect()
    {
        Client?.Disconnect();
        Server?.Stop();
        
        Clear();
    }


    private void OnClientConnected()
    {
        UIManager.Instance.SwitchUIState(UIState.Lobby);
        ClientSend.SendUsername(UIManager.Instance.MainMenu.GetUsername());
    }
    
    private void OnServerStarted()
    {
        myId = 0;
        UIManager.Instance.SwitchUIState(UIState.Lobby);
        OnPlayerJoined(0, UIManager.Instance.MainMenu.GetUsername());
    }
    

    public void OnPlayerJoined(int playerId, string username, int tokenID = -1, bool ready = false)
    {
        if (username == "")
        {
            username = $"Player{playerId}";
        }
        
        Debug.Log($"{username} joined the game ({playerId})");
        
        if (PlayerManager.Instance.TryGetPlayer(playerId, out _)) return;
        PlayerManager.Instance.AddPlayer(playerId, username, tokenID, ready);
        
        if (isHost)
        {
            ServerSend.PlayerJoined(playerId, username, tokenID, ready);

            foreach (Player player in PlayerManager.Instance.players)
            {
                ServerSend.PlayerJoined(playerId, player.id, player.username, player.tokenID, player.ready);
            }
        }
        
        UIManager.Instance.LobbyUI.RefreshLobbyUI();
    }

    public void OnPlayerLeft(int playerId)
    {
        PlayerManager.Instance.RemovePlayer(playerId);
        UIManager.Instance.LobbyUI.RefreshLobbyUI();
        Debug.Log($"Player ({playerId}) disconnected");
    }
    

    private void Clear()
    {
        Client = null;
        Server = null;

        isHost = false;
        PlayerManager.Instance.players.Clear();
        
        UIManager.Instance.SwitchUIState(UIState.MainMenu);
    }

    private void OnApplicationQuit()
    {
        Disconnect();
    }
}
