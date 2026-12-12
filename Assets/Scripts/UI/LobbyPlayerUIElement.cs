using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerUIElement : MonoBehaviour
{
    [NonSerialized] public int id;
    
    public TMP_Text readyText;
    public TMP_Text playerNameText;
    public Image tokenImg;
    
    public Button readyButton;
    public TMP_Text readyBtnText;
    public Image readyBtnImage;
    
    private LobbyUIManager lobbyUIManager;
    
    private Color NotReadyColor = new Color(0.8f, 0.15f, 0.15f);
    private Color ReadyColor = new Color(0.15f, 0.65f, 0.25f);

    public void SetupReadyBtn(LobbyUIManager manager, bool isLocalPlayer)
    {
        lobbyUIManager = manager;

        if (readyButton == null)
        {
            return;
        }
        
        readyButton.onClick.RemoveAllListeners();
        readyButton.interactable = isLocalPlayer;
        
        Debug.Log("Ready button setup. Local player: " + isLocalPlayer);

        if (isLocalPlayer)
        {
            Debug.Log("READY BUTTON CLICKED");
            readyButton.onClick.AddListener(lobbyUIManager.ToggleReady);
        }
    }
    
    public void SetReadyText(bool ready)
    {
        string stateText = ready ? "READY" : "NOT READY";
        Color stateColor = ready ?  ReadyColor : NotReadyColor;

        if (readyBtnText != null)
        {
            readyBtnText.text = stateText;
        }

        if (readyText != null)
        {
            readyText.text = stateText;
        }

        if (readyBtnImage != null)
        {
            readyBtnImage.color = stateColor;
        }
    }

    public void SetPlayerNameText(string playerName)
    {
        playerNameText.text = playerName;
    }
    
    public void SetTokenImg(Sprite sprite)
    {
        tokenImg.sprite = sprite;
        tokenImg.enabled = sprite != null;
    }
}