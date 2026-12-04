
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public TMP_Text coinText;
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public TMP_Text priceText;
    public TMP_Text messageText;

    public Button purchaseButton;

    private CharacterData m_selectedMonster;
    private AbilityData m_selectedAbility;

    [Header("Purchase Sound")] 
    [SerializeField] private AudioSource purchaseAudioSource;
    [SerializeField] private AudioClip coinSound;
    
    [Header("Shop Slots")]
    public ShopRoundManager shopRoundManager;
    

    void Start()
    {
        purchaseButton.onClick.AddListener(PurchaseSelectedItem);
        UpdateCoins();
    }

    public void SelectMonster(CharacterData monster)
    {
        if (monster == null)
            return;

        m_selectedMonster = monster;
        m_selectedAbility = null;

        nameText.text = monster.characterName;
        descriptionText.text = monster.description;
        priceText.text = monster.price.ToString();

        messageText.text = "";
    }

    public void SelectAbility(AbilityData ability)
    {
        if (ability == null)
            return;

        m_selectedAbility = ability;
        m_selectedMonster = null;

        nameText.text = ability.abilityName;
        descriptionText.text = ability.description;
        priceText.text = ability.price.ToString();

        messageText.text = "";
    }

    void PurchaseSelectedItem()
    {
        if (m_selectedMonster != null)
        {
            PurchaseMonster();
        }
        else if (m_selectedAbility != null)
        {
            PurchaseAbility();
        }
        else
        {
            messageText.text = "Select an item first!";
        }
    }

   
    void PurchaseMonster()
    {
        if (m_selectedMonster == null)
            return;

        if (shopRoundManager == null)
        {
            Debug.LogError("ShopRoundManager is not assigned!");
            return;
        }

        // Check if the monster is available
        if (!shopRoundManager.CanPurchase(m_selectedMonster))
        {
            messageText.text = "Monster is not available!";
            return;
        }

        if (ShopInventory.Instance == null)
            return;

        // Check coins and purchase monster
        if (!ShopInventory.Instance.SpendCoins(m_selectedMonster.price))
        {
            messageText.text = "Not enough coins!";
            return;
        }

        // Save the monster before clearing selection
        CharacterData purchasedMonster = m_selectedMonster;

        // Add monster to inventory
        ShopInventory.Instance.AddMonster(purchasedMonster);

        // Remove monster from its shop slot
        shopRoundManager.OnMonsterPurchased(purchasedMonster);

        // Clear selection
        ClearShopSelection();

        // Show purchase message
        messageText.text = "Purchased " +
                           purchasedMonster.characterName + "!";

        UpdateCoins();

        // Play coin purchase sound
        if (purchaseAudioSource != null && coinSound != null)
        {
            purchaseAudioSource.pitch = Random.Range(0.95f, 1.1f);
            purchaseAudioSource.PlayOneShot(coinSound);
        }
    }


    void PurchaseAbility()
    {
        if (!ShopInventory.Instance.AbilitiesUnlocked())
        {
            messageText.text = "Abilities are locked in Level 1!";
            return;
        }

        if (!ShopInventory.Instance.SpendCoins(m_selectedAbility.price))
        {
            messageText.text = "Not enough coins!";
            return;
        }

        ShopInventory.Instance.AddAbility(m_selectedAbility);

        messageText.text = "Purchased " + m_selectedAbility.abilityName + "!";

        UpdateCoins();
    }

    public void UpdateCoins()
    {
        if (coinText != null && ShopInventory.Instance != null)
        {
            coinText.text = "Coins: " + ShopInventory.Instance.Coins;
        }
    }
    
    
    public void ClearSelectedMonster()
    {
        m_selectedMonster = null;

        // Keep an ability selection if one is active
        if (m_selectedAbility != null)
            return;

        nameText.text = "";
        descriptionText.text = "";
        priceText.text = "";
    }

    public void ShowShopMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
    
    public void ClearShopSelection()
    {
        m_selectedMonster = null;
        m_selectedAbility = null;

        if (nameText != null)
            nameText.text = "";

        if (descriptionText != null)
            descriptionText.text = "";

        if (priceText != null)
            priceText.text = "";

        if (messageText != null)
            messageText.text = "";
    }

}
