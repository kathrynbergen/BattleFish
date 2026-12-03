using System.Collections.Generic;

public class MeteorSpell : SpellAction
{
    // check if no valid targets, in which case it can't be used
    protected override bool CanActivateSpellEffect()
    {
        if (combatManager == null) combatManager = FindFirstObjectByType<CombatManager>();

        if (combatManager == null || combatManager.activeEnemyCharacters.Count == 0)
        {
            print("no valid target");
            return false;
        }

        return true;
    }

    // -5 dmg to first 3 enemies in the lineup
    protected override void ActivateSpellEffect()
    {
        PlaySpellVisual();
        List<CharacterStats> targets = new List<CharacterStats>();
        // adds first 3 enemies in lineup (if < 3 enemies, adds as many as possible)
        for (int i = 0; i < combatManager.activeEnemyCharacters.Count && i < 3; i++)
        {
            targets.Add(combatManager.activeEnemyCharacters[i].GetComponent<CharacterStats>());
        }

        foreach (CharacterStats target in targets)
        {
            target.TakeDamage(5);
            print("Meteor struck " + target.characterName + " for 5 damage");
        }
    }

    protected override void PlaySpellVisual()
    {
        PlaySpellVisualForDuration(0.5f); // meteor is displayed for 0.5 seconds
    }
}
