using System.Collections.Generic;
using UnityEngine;

public class DemonCharacterAction : CharacterAction
{
    [SerializeField] private CharacterData ratData; // for summoning the rat
    private int turnCounter;

    public override void OnTurnAction(List<CharacterStats> allies, List<CharacterStats> enemies)
    {
        turnCounter++;
        
        // summons every third turn
        if (turnCounter % 3 == 0)
        {
            CombatManager combatManager = FindFirstObjectByType<CombatManager>();
            if (combatManager == null)
            {
                print("combat manager was not found");
            }
            else if (ratData == null)
            {
                print("ratData was null");
            }
            else
            {
                // summon enemy and end turn
                combatManager.SummonEnemyAtFront(ratData);
                return;
            }
        }

        CharacterStats target = DecideTarget(enemies);
        if (target == null)
        {
            print("no target available");
            return;
        }
        int damage = CalculateDamage(target);
        
        DealDamage(target, damage);
    }
    
    // attacks the first enemy in front of them for 100% dmg
    private CharacterStats DecideTarget(List<CharacterStats> targetableCharacters)
    {
        // check for empty target list
        if (targetableCharacters.Count == 0) return null;
        
        // attack the first enemy
        return targetableCharacters[0];
    }
}
