using UnityEngine;
using System;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    // The HUD will listen to this later
    public event Action<ItemType, int> OnItemChanged;

    private int[] counts = new int[Enum.GetValues(typeof(ItemType)).Length];

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Add(ItemType type, int amount = 1)
    {
        counts[(int)type] += amount;
        OnItemChanged?.Invoke(type, counts[(int)type]);
        Debug.Log($"{type}: {counts[(int)type]}");
    }

    public int Get(ItemType type) => counts[(int)type];

    public bool Has(ItemType type, int amount) => counts[(int)type] >= amount;
    public void ResetAll()
{
    for (int i = 0; i < counts.Length; i++)
    {
        counts[i] = 0;
        OnItemChanged?.Invoke((ItemType)i, 0);
    }
}
}