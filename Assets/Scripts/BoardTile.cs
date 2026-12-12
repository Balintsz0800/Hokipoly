using UnityEngine;

public class BoardTile : MonoBehaviour
{
    [SerializeField] private TileType tileType;
    [SerializeField] private GameObject highLight;
    
    [SerializeField] private string displayName;
    [SerializeField] private int price;
    [SerializeField] private int rent;
    [SerializeField] private int colorGroup = -1;
    [SerializeField] private int taxAmount;

    [SerializeField] private Renderer ownerMarker;

    public TileType Type => tileType;
    public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
    public int Price => price;
    public int Rent => rent;
    public int ColorGroup => colorGroup;
    public int TaxAmount => taxAmount;
    public bool IsProperty => (tileType == TileType.Buyable || tileType == TileType.Purchased) && price > 0;

    private void Start()
    {
        SetHighLight(false);
        SetOwnerColor(null);
    }

    public void SetHighLight(bool active)
    {
        if (highLight != null)
        {
            highLight.SetActive(active);
        }
    }

    public void SetOwnerColor(Color? color)
    {
        if (ownerMarker == null) return;

        ownerMarker.enabled = color.HasValue;
        if (color.HasValue)
        {
            ownerMarker.material.color = color.Value;
        }
    }
    
    public void Configure(TileType type, string newName, int newPrice, int newRent, int group, int tax)
    {
        tileType = type;
        displayName = newName;
        price = newPrice;
        rent = newRent;
        colorGroup = group;
        taxAmount = tax;
    }
}


public enum TileType
{
    Buyable,
    Purchased,
    Prison,
    Finder,
    Start,
    Card,
    Bank,
    Tax,
    GoToJail
}
