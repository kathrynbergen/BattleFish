public class LightningSpell : SpellAction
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

        CharacterStats firstEnemy = combatManager.activeEnemyCharacters[0];
        if (firstEnemy == null || firstEnemy.data == null || firstEnemy.data.isBoss)
        {
            print("cannot use lightning on a boss");
            return false;
        }

        return true;
    }

    // -50% of first enemy’s max HP (except for boss)
    protected override void ActivateSpellEffect()
    {
        PlaySpellVisual();
        CharacterStats target = combatManager.activeEnemyCharacters[0];
        int damage = (int)(target.MaxHealth * 0.5f); // dmg is 50% enemy max health
        target.TakeDamage(damage);
        print("Lightning hit " + target.characterName + " for " + damage + " damage");
    }

    protected override void PlaySpellVisual()
    {
        PlaySpellVisualOnce(); // lightning plays once, then disappears
    }
}
