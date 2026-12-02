using System;
using UnityEngine;

public class SpellAction : MonoBehaviour
{
    public AbilityData data;
    [SerializeField] protected CombatManager combatManager;
    
    // should be called when player tries to use a spell in combat
    public void OnSpellClicked() 
    {
        // null checks
        if (data == null)
        {
            print("spell data is null");
            return;
        }

        if (ShopInventory.Instance == null)
        {
            print("unable to use ability");
            return;
        }

        // check if you can use this ability
        int availableCharges = ShopInventory.Instance.GetAbilityCount(data);
        if (availableCharges <= 0 || !CanActivateSpellEffect() || !ShopInventory.Instance.TryUseAbility(data))
        {
            print("unable to use ability");
            return;
        }

        ActivateSpellEffect(); // use spell
        print("Used " + data.abilityName + ". Charges remaining: " + ShopInventory.Instance.GetAbilityCount(data));
    }

    // if not overridde, returns true, otherwise evaluates conditions to see if spell can be used (ex. lightning cant be used on a boss)
    protected virtual bool CanActivateSpellEffect() { return true; }
    protected virtual void ActivateSpellEffect() { } // should enact spell effect
}
