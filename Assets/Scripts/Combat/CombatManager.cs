using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    [SerializeField] private Canvas combatCanvas;
    private List<CharacterData> enemyCharacters = new List<CharacterData>();
    
    private CharacterData enemyWave1Character;
    private CharacterData enemyWave2Character;
    private CharacterData enemyWave3Character;
    private CharacterData enemyWave4Character;
    private CharacterData enemyWave5Character;

    // holds actual character spawned prefab instances
    public List<CharacterStats> activePlayerCharacters = new List<CharacterStats>();
    public List<CharacterStats> activeEnemyCharacters = new List<CharacterStats>();
    private int[] initialEnemyTypeCounts;

    private float centerOffset = 2f;
    private float characterSpacing = 1.8f;
    private float RoundDuration = 1f;
    private float AttackDistance = 0.6f;
    private float AttackMoveDuration = 0.17f;

    private Coroutine combatTurnTimer;

    private CombatUI combatUI = null;
    private CombatButton combatButton;

    private void Awake()
    {
        if (combatCanvas != null)
        {
            combatUI = combatCanvas.GetComponentInChildren<CombatUI>(true);
            combatButton = combatCanvas.GetComponentInChildren<CombatButton>(true);
        }
    }

    public void SetupCombat(int currentWave, List<CharacterData> playerLineup)
    {
        if (combatButton != null)
        {
            // show button when combat starts
            Button startButton = combatButton.GetComponentInChildren<UnityEngine.UI.Button>(true);
            if (startButton != null) startButton.gameObject.SetActive(true);
        }

        ClearCharacters(activePlayerCharacters);
        ClearCharacters(activeEnemyCharacters);
        InstantiatePlayerTeam(playerLineup);
        InstantiateEnemyTeam(enemyCharacters);
        int[] playerTypeCounts = DetermineTypeBonuses(activePlayerCharacters);
        int[] enemyTypeCounts = DetermineTypeBonuses(activeEnemyCharacters);
        initialEnemyTypeCounts = enemyTypeCounts;
        ApplyTeamTypeEffects(activePlayerCharacters, playerTypeCounts);
        ApplyTeamTypeEffects(activeEnemyCharacters, enemyTypeCounts);
        
        if (combatCanvas != null && combatUI == null) combatUI = combatCanvas.GetComponent<CombatUI>();
        if (combatUI != null)
        {
            combatUI.UpdateWaveUI(currentWave);
            combatUI.UpdateTypeEffectUI(playerTypeCounts, enemyTypeCounts);
        }
        else Debug.LogError("CombatManager could not find a CombatUI component under its combat canvas.", this);
    }

    private int[] DetermineTypeBonuses(List<CharacterStats> team)
    {
        int[] typeCounts = new int[System.Enum.GetValues(typeof(Type)).Length];
        foreach (Type type in System.Enum.GetValues(typeof(Type)))
        {
            int count = 0;
            foreach (CharacterStats character in team)
            {
                if (character == null || character.Types == null) continue;

                foreach (Type characterType in character.Types)
                {
                    if (characterType != type) continue;
                    count++;
                    break; 
                }
            }

            typeCounts[(int)type] = count;
        }

        return typeCounts;
    }

    private void ApplyTeamTypeEffects(List<CharacterStats> team, int[] typeCounts)
    {
        foreach (CharacterStats character in team)
        {
            if (character != null) character.ApplyTeamTypeEffects(typeCounts);
        }
    }

    public void AddWaveCharacters(int wave)
    {
        CharacterData character;
        switch (wave)
        {
            case 1: 
                character = enemyWave1Character; 
                break;
            case 2: 
                character = enemyWave2Character;
                break;
            case 3: 
                character = enemyWave3Character;
                break;
            case 4: 
                character = enemyWave4Character;
                break;
            case 5: 
                character = enemyWave5Character;
                break;
            default:
                Debug.Log("wave count greater than available characters to add");
                return;
        }

        if (character != null) enemyCharacters.Add(character);
        else Debug.LogWarning($"No enemy configured for wave {wave}.", this);
    }

    public void SetWaveCharacters(CharacterData wave1, CharacterData wave2, CharacterData wave3, CharacterData wave4, CharacterData wave5)
    {
        enemyWave1Character = wave1;
        enemyWave2Character = wave2;
        enemyWave3Character = wave3;
        enemyWave4Character = wave4;
        enemyWave5Character = wave5;
    }

    private static void ClearCharacters(List<CharacterStats> characters)
    {
        foreach (CharacterStats character in characters)
        {
            if (character != null) Destroy(character.gameObject);
        }

        characters.Clear();
    }

    private void InstantiatePlayerTeam(List<CharacterData> monsters)
    {
        activePlayerCharacters.Clear();
        for (int i = 0; i < monsters.Count; i++)
        {
            CharacterData monster = monsters[i];
            if (monster == null) continue;
            if (monster.prefab == null)
            {
                Debug.LogError($"Character data {monster.name} has no combat prefab assigned.", monster);
                continue;
            }

            Vector3 position = transform.position + Vector3.right * -1f * (centerOffset + i * characterSpacing);
            CharacterStats character = Instantiate(monster.prefab, position, Quaternion.identity);
            character.Initialize(monster);
            FlipCharacterSprites(character);
            activePlayerCharacters.Add(character);
        }
    }

    private void FlipCharacterSprites(CharacterStats character)
    {
        SpriteRenderer[] spriteRenderers = character.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void InstantiateEnemyTeam(List<CharacterData> monsters)
    {
        activeEnemyCharacters.Clear();
        for (int i = 0; i < monsters.Count; i++)
        {
            CharacterData monster = monsters[i];
            if (monster == null) continue;
            if (monster.prefab == null)
            {
                print("prefab not assigned");
                continue;
            }

            Vector3 position = transform.position + Vector3.right * (centerOffset + i * characterSpacing);
            CharacterStats character = Instantiate(monster.prefab, position, Quaternion.identity);
            character.Initialize(monster);
            activeEnemyCharacters.Add(character);
        }
    }

    // used by the boss
    public void SummonEnemyAtFront(CharacterData monster)
    {
        if (monster == null || monster.prefab == null)
        {
            print("failed to spawn monster in front");
            return;
        }

        // create new summon
        CharacterStats summonedCharacter = Instantiate(monster.prefab, transform.position, Quaternion.identity);
        summonedCharacter.Initialize(monster);
        activeEnemyCharacters.Insert(0, summonedCharacter);
        
        // apply team buffs
        if (initialEnemyTypeCounts != null)
        {
            summonedCharacter.ApplyTeamTypeEffects(initialEnemyTypeCounts);
        }
        RepositionTeam(activeEnemyCharacters, 1f); // adjust positioning for the new character
    }

    public void StartCombatSequence()
    {
        if (combatTurnTimer != null) return;
        if (ShopInventory.Instance != null) ShopInventory.Instance.SetCombatInProgress(true);
        
        // fly-in popup
        StartCoroutine(combatUI.StartGamePopup());
        // start actual combat
        combatTurnTimer = StartCoroutine(CombatCycleTimer());
    }

    IEnumerator CombatCycleTimer()
    {
        // pause before the first round
        yield return new WaitForSeconds(RoundDuration);

        while (activePlayerCharacters.Count > 0 && activeEnemyCharacters.Count > 0)
        {
            yield return new WaitForSeconds(1f);
            RunTurnActions(activePlayerCharacters[0], true);
            RunTurnActions(activeEnemyCharacters[0], false);

            // Let the attack motion finish before removing defeated characters
            float deathCheckDelay = AttackMoveDuration * 2f + 0.05f; // full animation (forward and back) plus a small buffer
            yield return new WaitForSeconds(deathCheckDelay);
            CheckForDeath();

            if (activePlayerCharacters.Count == 0 || activeEnemyCharacters.Count == 0)
                break;

            // Actions remain one second apart, with the animation finishing first
            yield return new WaitForSeconds(RoundDuration - deathCheckDelay);
        }

        yield return new WaitForSeconds(1f); // wait for 1 second before ending the round so players can see outcome
        bool playerWon = activePlayerCharacters.Count > 0 && activeEnemyCharacters.Count == 0; // check if player won
        combatTurnTimer = null;
        if (ShopInventory.Instance != null) ShopInventory.Instance.SetCombatInProgress(false);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndCombat(playerWon);
        }
    }

    // runs character's CharacterAction
    private void RunTurnActions(CharacterStats activeCharacter, bool isPlayer)
    {
        if (activeCharacter == null) return;

        if (activeCharacter.LoseNextTurn)
        {
            activeCharacter.LoseNextTurn = false;
            print(activeCharacter.characterName + " lost this turn");
            return;
        }

        CharacterAction activeCharacterAction = activeCharacter.GetComponent<CharacterAction>();
        if (activeCharacterAction == null) return;

        AnimateAttack(activeCharacter, isPlayer);

        if (isPlayer) activeCharacterAction.OnTurnAction(activePlayerCharacters, activeEnemyCharacters);
        else activeCharacterAction.OnTurnAction(activeEnemyCharacters, activePlayerCharacters);
    }

    private void AnimateAttack(CharacterStats attacker, bool isPlayer)
    {
        Transform attackerTransform = attacker.transform;
        Vector3 startPosition = attackerTransform.position;
        Vector3 attackPosition = startPosition + Vector3.right * (isPlayer ? AttackDistance : -AttackDistance);

        DOTween.Sequence().Append(attackerTransform.DOMove(attackPosition, AttackMoveDuration).SetEase(Ease.OutQuad))
            .Append(attackerTransform.DOMove(startPosition, AttackMoveDuration).SetEase(Ease.InQuad)).SetTarget(attackerTransform).SetLink(attacker.gameObject);
    }

    private void CheckForDeath()
    {
        List<CharacterStats> dyingCharacters = new List<CharacterStats>();
        // find all characters who are dying this round
        foreach (CharacterStats character in activePlayerCharacters)
        {
            if (character != null && character.Health <= 0)
            {
                dyingCharacters.Add(character);
            }
        }
        foreach (CharacterStats character in activeEnemyCharacters)
        {
            if (character != null && character.Health <= 0)
            {
                dyingCharacters.Add(character);
            }
        }
        // kill them
        foreach (CharacterStats dead in dyingCharacters)
        {
            ResolveDeath(dead);
        }
    }

    private void ResolveDeath(CharacterStats deadCharacter)
    {
        print(deadCharacter.name + " dead");
        // remove from game screen
        Destroy(deadCharacter.gameObject);

        // Remove and re-space only the team this character belonged to.
        if (activePlayerCharacters.Contains(deadCharacter))
        {
            activePlayerCharacters.Remove(deadCharacter);
            RepositionTeam(activePlayerCharacters, -1f);
        }
        else if (activeEnemyCharacters.Contains(deadCharacter))
        {
            activeEnemyCharacters.Remove(deadCharacter);
            RepositionTeam(activeEnemyCharacters, 1f);
        }
    }

    private void RepositionTeam(List<CharacterStats> characters, float side)
    {
        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i] == null) continue;
            
            characters[i].transform.DOKill(true);// stops all movement so that DOTween doesn't override spawning reposition
            characters[i].transform.position = transform.position + Vector3.right * side * (centerOffset + i * characterSpacing);
        }
    }
}
