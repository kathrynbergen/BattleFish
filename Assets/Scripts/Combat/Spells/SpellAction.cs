using UnityEngine;

public class SpellAction : MonoBehaviour
{
    [Header("Spell Information")]
    public AbilityData data;
    
    // should be called when player tries to use a spell in combat
    public void OnSpellClicked() 
    {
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

        int availableCharges = ShopInventory.Instance.GetAbilityCount(data);
        if (availableCharges <= 0 || !ShopInventory.Instance.TryUseAbility(data))
        {
            print("unable to use ability");
            return;
        }

        ActivateSpellEffect(); // use spell
        print("Used " + data.abilityName + ". Charges remaining: " + ShopInventory.Instance.GetAbilityCount(data));
    }

    protected virtual void ActivateSpellEffect() { } // should enact spell effect
}
