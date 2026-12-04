using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public CharacterData data;
    [SerializeField] private SpriteRenderer sprite;

    public bool LoseNextTurn;
    public string characterName;
    public int Damage;
    public int Health;
    public int MaxHealth;
    public Type[] Types;
    private DamageTakenDisplay damageTakenDisplay;
    private int flyingCount;
    private int landCount;
    private int smallCount;

    private Coroutine flashingCoroutine;

    // sets initial values based on their data
    public void Initialize(CharacterData characterData)
    {
        LoseNextTurn = false;
        data = characterData;
        characterName = data.characterName;
        Damage = data.damage;
        Health = data.health;
        MaxHealth = data.health;
        Types = data.type;
        flyingCount = 0;
        landCount = 0;
        smallCount = 0;
        damageTakenDisplay = GetComponentInChildren<DamageTakenDisplay>(true);
    }

    public void ApplyTeamTypeEffects(int[] typeCounts)
    {
        flyingCount = typeCounts[(int)Type.Flying];
        landCount = typeCounts[(int)Type.Land];
        smallCount = typeCounts[(int)Type.Small];

        int largeCount = typeCounts[(int)Type.Large];
        MaxHealth += largeCount;
        Health += largeCount;
    }

    public bool HasFlyingDodge()
    {
        // if there are flying characters on the team, chance to dodge is n*10%
        if ((flyingCount > 0) && (Random.value < (flyingCount * 0.1f)))
        {
            if (damageTakenDisplay != null) damageTakenDisplay.ShowDamageTakenText("dodged!");
            return true;
        }

        return false;
    }

    public bool HasLandCriticalHit()
    {
        // if there are land animals on the team, chance to crit is n*5%
        if (landCount > 0 && Random.value < landCount * 0.05f)
        {
            print("critical!");
            return true;
        }
        return false;
    }

    public int GetLowHealthDamageBonus()
    {
        // bonus damage (+n dmg) when <=50% of max health
        if (smallCount > 0 && Health > 0 && Health * 2 <= MaxHealth)
        {
            print("+"+smallCount+"dmg bonus");
            return smallCount;
        }
        return 0;
    }

    public void TakeDamage(int amount)
    {
        // check if they take damage at all
        if (amount > 0 && HasFlyingDodge()) return;

        // damage taken is in range of 0<=dmg being dealt<=health - cannot deal more damage than their current health, or negative dmg
        int damageTaken = Mathf.Min(Mathf.Max(Health, 0), Mathf.Max(amount, 0));
        Health -= damageTaken;

        // update display
        if (damageTaken > 0 && damageTakenDisplay != null) damageTakenDisplay.ShowDamage(damageTaken);
        
        // flash red
        if (flashingCoroutine != null) StopCoroutine(flashingCoroutine);
        flashingCoroutine = StartCoroutine(FlashRedOnHit());
    }

    private IEnumerator FlashRedOnHit()
    {
        if (sprite == null) yield break;
        
        sprite.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        sprite.color = Color.white;
    }
}
