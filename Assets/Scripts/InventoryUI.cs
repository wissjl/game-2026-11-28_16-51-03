using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Counter texts")]
    public TMP_Text woodText;
    public TMP_Text ironText;
    public TMP_Text crystalText;

    [Header("Required amounts")]
    public int woodNeeded = 3;
    public int ironNeeded = 2;
    public int crystalNeeded = 3;

    void Start()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnItemChanged += Refresh;
        }
        RefreshAll();
    }

    void OnDestroy()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnItemChanged -= Refresh;
        }
    }

    void RefreshAll()
    {
        if (Inventory.Instance == null) return;
        Refresh(ItemType.Wood, Inventory.Instance.Get(ItemType.Wood));
        Refresh(ItemType.Iron, Inventory.Instance.Get(ItemType.Iron));
        Refresh(ItemType.Crystal, Inventory.Instance.Get(ItemType.Crystal));
    }

    void Refresh(ItemType type, int count)
    {
        switch (type)
        {
            case ItemType.Wood:
                woodText.text = count + "/" + woodNeeded;
                break;
            case ItemType.Iron:
                ironText.text = count + "/" + ironNeeded;
                break;
            case ItemType.Crystal:
                crystalText.text = count + "/" + crystalNeeded;
                break;
        }
    }
}