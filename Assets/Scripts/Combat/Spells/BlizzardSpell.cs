public class BlizzardSpell : SpellAction
{
    // check if no valid targets or if trying to use on a boss, in which case it can't be used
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

    // First enemy loses their next turn
    protected override void ActivateSpellEffect()
    {
        CharacterStats target = combatManager.activeEnemyCharacters[0];
        // Lose their next turn - addme
        print("blizzard incomplete");
    }
}