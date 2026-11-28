using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAction : MonoBehaviour
{
    protected CharacterStats myStats;

    protected virtual void Awake()
    {
        myStats = GetComponent<CharacterStats>();
    }

    public virtual void OnTurnAction(List<CharacterStats> allies, List<CharacterStats> enemies)
    {
        print(myStats.data.characterName + "'s turn - no specific OnTurnAction defined");
    }

    protected void DealDamage(CharacterStats target, int damageAmount)
    {
        if (target == null) return;

        int damage = damageAmount + myStats.GetLowHealthDamageBonus(); // if <=50% HP and effect is active, adds bonus dmg
        if (myStats.HasLandCriticalHit()) damage *= 2; // if team effect is active and chance hits, critical hit
        target.TakeDamage(damage);
    }

    protected int CalculateDamage(CharacterStats target)
    {
        if (myStats == null)
        {
            myStats = GetComponent<CharacterStats>();
        }

        if (myStats == null)
        {
            Debug.LogError("no characterstats component found");
            return 0;
        }

        if (target == null)
        {
            Debug.LogError("target is null");
            return 0;
        }

        return myStats.Damage;
        //return (int)(myStats.Damage*CalculateTypeAdvantageMult(target));
    }
    /*
     // outdated method - was used for proof of concept for type advantages - keeping for now in case we want to use it
    protected float CalculateTypeAdvantageMult(CharacterStats target)
    {
        int count = Enum.GetNames(typeof(Type)).Length;
        
        if (myStats.Type == target.Type)
        {
            print("same type");
            return 1f; // same type, no mult
        }
        
        if ((int)myStats.Type == ((int)target.Type + 1) % count)
        {
            print("advantage");
            return 1.5f; // advantage, extra damage
        }
        
        if ((int)myStats.Type == ((int)target.Type - 1) % count)
        {
            print("disadvantage");
            return 0.5f; // disadvantage, less damage
        }

        return 1; // no effect
    }
    */

}
