
using System.Collections.Generic;
using UnityEngine;

public class ShopRoundManager : MonoBehaviour
{
    [Header("All Available Monsters")]
    public List<CharacterData> monsterPool =
        new List<CharacterData>();

    [Header("Shop Slots")]
    public ShopMonsterSlotUI[] shopSlots =
        new ShopMonsterSlotUI[3];

    [Header("Reroll")]
    public int rerollCost = 100;

    [Header("References")]
    public ShopManager shopManager;

    void Start()
    {
        // Connect the slots to this manager
        foreach (ShopMonsterSlotUI slot in shopSlots)
        {
            if (slot != null)
                slot.Initialize(this);
        }

        // Generate the first shop
        StartNewRound();
    }

    public void StartNewRound()
    {
        RefreshShop();
    }

    public void RefreshShop()
    {
        // Clear the previous selection
        if (shopManager != null)
            shopManager.ClearShopSelection();

        // Create a list of unique monster types
        List<CharacterData> available =
            new List<CharacterData>();

        foreach (CharacterData monster in monsterPool)
        {
            if (monster != null && !available.Contains(monster))
                available.Add(monster);
        }

        // Shuffle the available monsters
        for (int i = available.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            CharacterData temp = available[i];
            available[i] = available[randomIndex];
            available[randomIndex] = temp;
        }

        // Assign monsters to the three slots
        for (int i = 0; i < shopSlots.Length; i++)
        {
            if (shopSlots[i] == null)
                continue;

            if (i < available.Count)
                shopSlots[i].SetMonster(available[i]);
            else
                shopSlots[i].SetMonster(null);
        }
    }

    public void SelectMonster(CharacterData monster)
    {
        if (shopManager == null)
            return;

        if (!CanPurchase(monster))
            return;

        shopManager.SelectMonster(monster);
    }

    public bool CanPurchase(CharacterData monster)
    {
        if (monster == null)
            return false;

        foreach (ShopMonsterSlotUI slot in shopSlots)
        {
            if (slot != null && slot.Monster == monster)
                return true;
        }

        return false;
    }

    public void OnMonsterPurchased(CharacterData monster)
    {
        // Empty the slot containing this monster
        foreach (ShopMonsterSlotUI slot in shopSlots)
        {
            if (slot != null && slot.Monster == monster)
            {
                slot.SetMonster(null);
                break;
            }
        }
    }

    public void RerollShop()
    {
        if (ShopInventory.Instance == null)
            return;

        // Spend 100 coins
        if (!ShopInventory.Instance.SpendCoins(rerollCost))
        {
            if (shopManager != null)
                shopManager.ShowShopMessage("Not enough coins!");

            return;
        }

        // Generate three new monster options
        RefreshShop();

        if (shopManager != null)
        {
            shopManager.UpdateCoins();
            shopManager.ShowShopMessage("Shop rerolled!");
        }
    }
}
