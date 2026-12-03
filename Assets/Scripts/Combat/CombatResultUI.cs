using TMPro;
using UnityEngine;

public class CombatResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;

    private void Awake()
    {
        if (resultText == null)
        {
            TMP_Text[] childTexts = GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text childText in childTexts)
            {
                if (childText.name == "WonLost-Text")
                {
                    resultText = childText;
                    break;
                }
            }
        }
    }

    public void ShowResult(bool playerWon, int wave, int coinsGained)
    {
        if (resultText == null)
        {
            Debug.LogError("CombatResultUI is missing its result text reference.", this);
            return;
        }

        if (playerWon)
        {
            resultText.text = "You won Wave " + wave + "!\nYou gained " + coinsGained + " coins.";
        }
        else
        {
            resultText.text = "You lost Wave " + wave + ".\nGame over!";
        }
    }
}
