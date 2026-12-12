using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private Transform playerHolder;
    
    [SerializeField] private GameObject rollButton;
    [SerializeField] private GameObject endTurnButton;
    
    [SerializeField] private GameObject buyPanel;
    [SerializeField] private TMP_Text buyText;
    [SerializeField] private Button buyButton;
    
    [SerializeField] private GameObject jailPanel;
    [SerializeField] private TMP_Text jailText;
    [SerializeField] private Button jailPayButton;
    [SerializeField] private Button jailCardButton;
    
    [FormerlySerializedAs("idk")]
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private TMP_Text logText;
    [SerializeField] private int logLines = 6;
    
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    private readonly Queue<string> logEntries = new Queue<string>();

    private void OnEnable()
    {
        HideControls();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }


    private void BuildPlayerList()
    {
        if (playerHolder == null) return;

        List<Player> players = PlayerManager.Instance.players;

        for (int i = 0; i < playerHolder.childCount; i++)
        {
            playerHolder.GetChild(i).gameObject.SetActive(false);
        }

        foreach (Player player in players)
        {
            PlayerListUIElement element = ElementFor(player.id);
            if (element == null) continue;

            element.gameObject.SetActive(true);
            element.SetPlayerName(player.username);
            element.SetMoney(player.money);
            element.SetTokenImage(UIManager.Instance.LobbyUI.GetTokenSprite(player.tokenID));
            element.SetTurn(GameManager.Instance != null && GameManager.Instance.CurrentTurnId == player.id);
            element.SetStatus(player.jailed, player.bankrupt);
        }
    }

    private PlayerListUIElement ElementFor(int playerId)
    {
        if (playerHolder == null || playerId < 0 || playerId >= playerHolder.childCount) return null;
        return playerHolder.GetChild(playerId).GetComponent<PlayerListUIElement>();
    }

    public void RefreshGameUI()
    {
        BuildPlayerList();
    }

    public void UpdateMoney(int playerId, int money)
    {
        PlayerListUIElement element = ElementFor(playerId);
        if (element != null) element.SetMoney(money);
    }

    public void SetTurn(int playerId)
    {
        foreach (Player player in PlayerManager.Instance.players)
        {
            PlayerListUIElement element = ElementFor(player.id);
            if (element != null) element.SetTurn(player.id == playerId);
        }
    }

    public void UpdatePlayerStatus(Player player)
    {
        PlayerListUIElement element = ElementFor(player.id);
        if (element != null) element.SetStatus(player.jailed, player.bankrupt);
    }
    

    public void HideControls()
    {
        SetActive(rollButton, false);
        SetActive(endTurnButton, false);
        SetActive(buyPanel, false);
        SetActive(jailPanel, false);
    }

    public void ShowRoll()
    {
        HideControls();
        SetActive(rollButton, true);
    }

    public void ShowEndTurn()
    {
        HideControls();
        SetActive(endTurnButton, true);
    }

    public void ShowBuy(string tileName, int price, bool canAfford)
    {
        HideControls();
        SetActive(buyPanel, true);
        if (buyText != null) buyText.text = $"Buy {tileName} for H {price}?";
        if (buyButton != null) buyButton.interactable = canAfford;
    }

    public void ShowJail(bool canPay, bool hasCard, int triesUsed)
    {
        HideControls();
        SetActive(jailPanel, true);
        SetActive(rollButton, true);

        if (jailText != null)
        {
            jailText.text = $"You're in jail.\nPay H {ServerGame.JailFine}, use a card, or roll for doubles " +
                            $"(try {triesUsed + 1}/{ServerGame.MaxJailTurns}).";
        }
        if (jailPayButton != null) jailPayButton.interactable = canPay;
        if (jailCardButton != null) jailCardButton.interactable = hasCard;
    }

    public void ShowGameOver(string text)
    {
        HideControls();
        SetActive(gameOverPanel, true);
        if (gameOverText != null) gameOverText.text = text;
        ShowMessage(text);
    }

    public void ShowMessage(string text, bool log = true)
    {
        if (statusText != null) statusText.text = text;
        if (log) AddToLog(text);
    }

    private void AddToLog(string text)
    {
        if (logText == null) return;

        logEntries.Enqueue(text);
        while (logEntries.Count > Mathf.Max(1, logLines)) logEntries.Dequeue();
        logText.text = string.Join("\n", logEntries);
    }
    
    public void Rolandice() => OnRollClicked();

    public void OnRollClicked()
    {
        HideControls();
        GameActions.Roll();
    }

    public void OnEndTurnClicked()
    {
        HideControls();
        GameActions.EndTurn();
    }

    public void OnBuyClicked()
    {
        HideControls();
        GameActions.BuyDecision(true);
    }

    public void OnSkipClicked()
    {
        HideControls();
        GameActions.BuyDecision(false);
    }

    public void OnPayJailClicked()
    {
        HideControls();
        GameActions.PayJail();
    }

    public void OnUseJailCardClicked()
    {
        HideControls();
        GameActions.UseJailCard();
    }

    public void OnLeaveGameClicked()
    {
        NetworkManager.Instance.Disconnect();
    }

    private static void SetActive(GameObject go, bool active)
    {
        if (go != null) go.SetActive(active);
    }
}
