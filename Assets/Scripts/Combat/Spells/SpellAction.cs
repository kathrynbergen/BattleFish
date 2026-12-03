using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SpellAction : MonoBehaviour
{
    public AbilityData data;
    
    [SerializeField] protected CombatManager combatManager;
    
    private GameObject visualRoot;
    private List<Animator> visualAnimators = new List<Animator>();
    private Coroutine visualCoroutine;
    
    // gets animator(s) for the spell
    private void Awake()
    {
        if (visualRoot == null)
        {
            string expectedName = null;
            
            // look for different game object depending on the spell type
            switch (GetType().Name)
            {
                case "MeteorSpell":
                    expectedName = "MeteorEffect";
                    break;
                case "LightningSpell":
                    expectedName = "LightningEffect";
                    break;
                case "BlizzardSpell":
                    expectedName = "BlizzardEffect";
                    break;
            }

            if (expectedName != null)
            {
                // search the Canvas hierarchy- include inactive objects bc spell visuals start disabled
                Transform[] children = transform.root.GetComponentsInChildren<Transform>(true);
                Transform foundVisual = Array.Find(children, child => child.name == expectedName);
                if (foundVisual != null) visualRoot = foundVisual.gameObject;
            }
        }

        if (visualRoot != null && visualAnimators.Count == 0) visualAnimators.AddRange(visualRoot.GetComponentsInChildren<Animator>(true));
    }
    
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

    // only plays visual once
    protected abstract void PlaySpellVisual();
    
    protected void PlaySpellVisualForDuration(float duration)
    {
        if (!StartSpellVisual()) return;
        visualCoroutine = StartCoroutine(HideSpellVisual(duration));
    }
    
    protected void PlaySpellVisualOnce()
    {
        if (!StartSpellVisual()) return;

        float clipDuration = 0f;
        foreach (Animator animator in visualAnimators)
        {
            if (animator == null) continue;
            clipDuration = Mathf.Max(clipDuration, animator.GetCurrentAnimatorStateInfo(0).length);
        }

        visualCoroutine = StartCoroutine(HideSpellVisual(clipDuration));
    }

    // Keep the visual active until StopSpellVisual is called (for status effects like for blizzard) 
    protected void StopSpellVisual()
    {
        if (visualCoroutine != null)
        {
            StopCoroutine(visualCoroutine);
            visualCoroutine = null;
        }

        if (visualRoot != null) visualRoot.SetActive(false);
    }

    protected bool StartSpellVisual()
    {
        if (visualRoot == null || visualAnimators.Count == 0)
        {
            print("cannot play visual");
            return false;
        }

        if (visualCoroutine != null) StopCoroutine(visualCoroutine);
        visualCoroutine = null;
        visualRoot.SetActive(true);
        // Restart every child Animator together (meteor has 3)
        foreach (Animator animator in visualAnimators)
        {
            if (animator == null) continue;
            animator.Rebind();
            animator.Update(0f);
            animator.Play(0, 0, 0f);
            animator.Update(0f);
        }

        return true;
    }
    
    protected Animator FindVisualAnimator(string childName)
    {
        if (visualRoot == null) return null;

        foreach (Animator animator in visualRoot.GetComponentsInChildren<Animator>(true))
        {
            if (animator.gameObject.name == childName) return animator;
        }

        return null;
    }

    // hidden at the end of the animation
    private IEnumerator HideSpellVisual(float duration)
    {
        yield return new WaitForSeconds(duration);
        if (visualRoot != null) visualRoot.SetActive(false);
        visualCoroutine = null;
    }
}
