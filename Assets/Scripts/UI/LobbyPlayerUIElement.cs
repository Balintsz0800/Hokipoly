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

    public void SetReadyText(bool ready)
    {
        if(ready)
        {
            readyText.color = Color.green;
            readyText.text = "READY";
        }
        else
        {
            readyText.color = Color.red;
            readyText.text = "NOT READY";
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