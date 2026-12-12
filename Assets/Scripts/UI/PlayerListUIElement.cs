using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerListUIElement : MonoBehaviour
{
    [SerializeField] private TMP_Text playerName;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private GameObject yourTurn;
    [SerializeField] private Image TokenImg;
    [SerializeField] private TMP_Text statusText;

    private CanvasGroup canvasGroup;

    public void SetPlayerName(string _playerName)
    {
        if (playerName != null) playerName.text = _playerName;
    }

    public void SetMoney(int _money)
    {
        if (moneyText != null) moneyText.text = $"H {_money}";
    }

    public void SetTurn(bool turn)
    {
        if (yourTurn != null) yourTurn.SetActive(turn);
    }

    public void SetTokenImage(Sprite _tokenImg)
    {
        if (TokenImg == null) return;
        TokenImg.sprite = _tokenImg;
        TokenImg.enabled = _tokenImg != null;
    }

    public void SetStatus(bool jailed, bool bankrupt)
    {
        if (statusText != null)
        {
            statusText.text = bankrupt ? "Bankrupt" : jailed ? "In jail" : "";
        }

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = bankrupt ? 0.4f : 1f;
    }
}
