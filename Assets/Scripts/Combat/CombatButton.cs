using UnityEngine;
using UnityEngine.UI;

public class CombatButton : MonoBehaviour
{
    [SerializeField] private CombatManager combatManager;
    public void OnStartButtonClick()
    {
        combatManager.StartCombatSequence();
        Button startButton = GetComponentInChildren<Button>(true);
        if (startButton != null) startButton.gameObject.SetActive(false); // hide button when combat starts
    }
}
