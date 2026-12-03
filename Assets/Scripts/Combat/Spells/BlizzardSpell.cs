using System.Collections;
using UnityEngine;

public class BlizzardSpell : SpellAction
{
    private Animator icicleAnimator;
    private Animator blizzardAnimator;
    private Coroutine statusVisualCoroutine;
    private Coroutine icicleVisualCoroutine;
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
        PlaySpellVisual();
        CharacterStats target = combatManager.activeEnemyCharacters[0];
        target.LoseNextTurn = true;
        if (statusVisualCoroutine != null) StopCoroutine(statusVisualCoroutine);
        statusVisualCoroutine = StartCoroutine(StopVisualWhenStatusEnds(target));
        print("blizzard activated!");
    }

    protected override void PlaySpellVisual()
    {
        icicleAnimator = FindVisualAnimator("Icicle");
        blizzardAnimator = FindVisualAnimator("BlizzardPassive");

        if (icicleAnimator == null || blizzardAnimator == null)
        {
            print("animator(s) are null");
            return;
        }

        // enable visuals
        icicleAnimator.gameObject.SetActive(true);
        blizzardAnimator.gameObject.SetActive(true);
        if (!StartSpellVisual()) return;

        if (icicleVisualCoroutine != null) StopCoroutine(icicleVisualCoroutine);
        icicleVisualCoroutine = StartCoroutine(HideIcicleAfterAnimation());
    }

    // Keep blizzard visible while its target still has the status effect
    private IEnumerator StopVisualWhenStatusEnds(CharacterStats target)
    {
        while (target != null && target.LoseNextTurn) yield return null;

        StopSpellVisual();
        if (icicleVisualCoroutine != null)
        {
            StopCoroutine(icicleVisualCoroutine);
            icicleVisualCoroutine = null;
        }
        statusVisualCoroutine = null;
    }

    private IEnumerator HideIcicleAfterAnimation()
    {
        float duration = icicleAnimator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(duration);
        if (icicleAnimator != null) icicleAnimator.gameObject.SetActive(false);
        icicleVisualCoroutine = null;
    }
}
