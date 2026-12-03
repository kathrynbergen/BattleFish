using UnityEngine;

public class LevelEnemies : MonoBehaviour
{
    public static LevelEnemies Instance { get; private set; }
    
    [Header("Level 1")]
    [SerializeField] private CharacterData[] level1Waves = new CharacterData[5];
    
    [Header("Level 2")]
    [SerializeField] private CharacterData[] level2Waves = new CharacterData[5];
    
    [Header("Level 3")]
    [SerializeField] private CharacterData[] level3Waves = new CharacterData[5];

    public CharacterData GetWaveCharacter(int level, int wave)
    {
        CharacterData[] levelWaves = null;
        switch (level)
        {
            case 1:
                levelWaves = level1Waves;
                break;
            case 2:
                levelWaves = level2Waves;
                break;
            case 3:
                levelWaves = level3Waves;
                break;
            default:
                print("invalid level #");
                break;
        }

        int waveIndex = wave - 1;
        if (levelWaves == null || waveIndex < 0 || waveIndex >= levelWaves.Length)
        {
            print("invalid index");
            return null;
        }

        return levelWaves[waveIndex];
    }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
