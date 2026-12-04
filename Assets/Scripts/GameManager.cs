using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// note: gamemanager is a singleton
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private CombatManager combatManager;
    
    [Header("Canvases")]
    [SerializeField] private Canvas shopCanvas;
    [SerializeField] private Canvas teamBuilderCanvas;
    [SerializeField] private Canvas combatCanvas;
    [SerializeField] private Canvas combatResultCanvas;
    
    [Header("UI Manager")]
    [SerializeField] private CombatResultUI combatResultUI;
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private TeamBuilderManager teamBuilderManager;
    [SerializeField] private ShopRoundManager shopRoundManager;
    
    [Header("Music")]
    [SerializeField] private MusicManager musicManager;

    private int currentWave = 1;
    private bool lastCombatWon;

    public int CurrentWave => currentWave;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        shopCanvas.enabled = true;
        teamBuilderCanvas.enabled = false;
        combatCanvas.enabled = false;
        
        if (combatResultCanvas != null) combatResultCanvas.enabled = false;
        if (LevelEnemies.Instance != null && ShopInventory.Instance != null)
        {
            int level = ShopInventory.Instance.CurrentLevel;
            combatManager.SetWaveCharacters(LevelEnemies.Instance.GetWaveCharacter(level, 1), LevelEnemies.Instance.GetWaveCharacter(level, 2),
                LevelEnemies.Instance.GetWaveCharacter(level, 3), LevelEnemies.Instance.GetWaveCharacter(level, 4), LevelEnemies.Instance.GetWaveCharacter(level, 5));
        }
        else Debug.LogError("Could not load wave enemies: LevelEnemies or ShopInventory is missing.");
        combatManager.AddWaveCharacters(currentWave);
        
        if (musicManager != null)
        {
            musicManager.PlayShopMusic();
        }
    }

    // Shop's next button -> goes to teambuilderCanvas
    public void GoToTeamBuilder()
    {
        Debug.Log("opening team builder");
        shopCanvas.enabled = false;
        teamBuilderCanvas.enabled = true;

        if (musicManager != null)
        {
            musicManager.PlayShopMusic();
        }
        if (teamBuilderManager != null)
        {
            Debug.Log("loading monster inventory");
            teamBuilderManager.LoadOwnedMonsters();
        }
        else
        {
            Debug.LogError("Team Builder Manager is not assigned");
        }
    }
    
    // teambuilderCanvas's back button
    public void BackToShop()
    {
        if (musicManager != null)
        {
            musicManager.PlayShopMusic();
        }
        
        teamBuilderCanvas.enabled = false;
        shopCanvas.enabled = true;
    }
    
    public void StartCombat() // starts from teambuilderCanvas now
    {
        
        if (teamBuilderManager != null)
        {
            bool hasMonster = false;

            foreach (CharacterData monster in teamBuilderManager.teamSlots)
            {
                if (monster != null)
                {
                    hasMonster = true;
                    break;
                }
            }

            if (!hasMonster)
            {
                Debug.Log("You need at least one monster to start battle!");
                return;
            }
            
            if (musicManager != null)
            {
                musicManager.PlayCombatMusic();
            }
        }

        print("start combat");
        // turn off teambuilder
        teamBuilderCanvas.enabled = false;
        // turn off shop
        shopCanvas.enabled = false;
        // turn on combat scene
        combatCanvas.enabled = true;
        // tell combatmanager to setup next combat wave
        combatManager.SetupCombat(currentWave, teamBuilderManager.GetLineup());
    }

    public void EndCombat(bool playerWon)
    {
        lastCombatWon = playerWon;
        int coinsGained = 500 + combatManager.activePlayerCharacters.Count * 50; // count live characters, player gains coins according to 500+50*remaining alive characters at end of round
        if (playerWon && ShopInventory.Instance != null)
        {
            ShopInventory.Instance.AddCoins(coinsGained);
        }
        if (combatCanvas != null) combatCanvas.enabled = false;
        if (combatResultCanvas != null) combatResultCanvas.enabled = true;
        if (combatResultUI != null)
        {
            combatResultUI.ShowResult(playerWon, currentWave, coinsGained);
        }
        else
        {
            Debug.Log("combatResultUI is null");
        }
    }

    public void ContinueAfterCombat()
    {
        if (combatResultCanvas != null) combatResultCanvas.enabled = false;

        if (!lastCombatWon)
        {
            ResetGame();
            SceneManager.LoadScene("Menu");
            return;
        }

        if (currentWave >= 5)
        {
            ResetGame();
            SceneManager.LoadScene("Menu");
            return;
        }

        currentWave++;
        combatManager.AddWaveCharacters(currentWave);

        // refresh shop for the next round
        if (shopRoundManager != null)
        {
            shopRoundManager.StartNewRound();
        }
        
        // return to shop
        teamBuilderCanvas.enabled = false;
        combatCanvas.enabled = false;
        
        if (shopCanvas != null) shopCanvas.enabled = true;
        if (shopManager != null) shopManager.UpdateCoins();
        
        if (musicManager != null)
        {
            musicManager.PlayShopMusic();
        }
    }

    private void ResetGame()
    {
        // clear inventory
        ShopInventory.Instance.OwnedAbilities = new List<AbilityData>();
        ShopInventory.Instance.OwnedMonsters = new List<CharacterData>();
        ShopInventory.Instance.ResetCoins(); // resets to starting coins
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
