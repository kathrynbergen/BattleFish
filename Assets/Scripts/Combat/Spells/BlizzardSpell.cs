public class BlizzardSpell : SpellAction
{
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
        target.LoseNextTurn = true;
        print("blizzard activated!");
    }
}
