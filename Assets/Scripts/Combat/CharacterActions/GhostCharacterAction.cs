using System.Collections.Generic;

public class GhostCharacterAction : CharacterAction
{
    public override void OnTurnAction(List<CharacterStats> allies, List<CharacterStats> enemies)
    {
        CharacterStats target = DecideTarget(enemies);
        CharacterStats randomTarget = decideRandomTarget(enemies);
        
        int damage = CalculateDamage(target);
        
        DealDamage(target, (int)(damage*0.75));
        DealDamage(randomTarget, (int)(damage*0.25));
    }
    
    // 75% damage to the first enemy, 25% damage to a random enemy.
    private CharacterStats DecideTarget(List<CharacterStats> targetableCharacters)
    {
        // check for empty target list
        if (targetableCharacters.Count == 0) return null;
        
        // always attacks first enemy in front of them
        return targetableCharacters[0];
    }

    private CharacterStats decideRandomTarget(List<CharacterStats> targetableCharacters)
    {
        // check for empty target list
        if (targetableCharacters.Count == 0) return null;
        
        // attack a random enemy out of the available targetable enemies
        int randomIndex = UnityEngine.Random.Range(0, targetableCharacters.Count);
        return targetableCharacters[randomIndex];
    }
    
}
