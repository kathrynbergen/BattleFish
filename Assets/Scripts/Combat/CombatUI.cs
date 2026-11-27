using TMPro;
using UnityEngine;

public class CombatUI : MonoBehaviour
{
    [SerializeField] private TMP_Text currentWaveText;
    [SerializeField] private TMP_Text playerTypeEffectText;
    [SerializeField] private TMP_Text enemyTypeEffectText;

    public void UpdateWaveUI(int currentWave)
    {
        if (currentWaveText == null)
        {
            Debug.LogError("CombatUI is missing its Current Wave Text reference.", this);
            return;
        }

        currentWaveText.text = $"Current wave: {currentWave}/5";
    }

    public void UpdateTypeEffectUI(int[] playerTypeCounts, int[] enemyTypeCounts)
    {
        UpdateTypeEffectText(playerTypeEffectText, playerTypeCounts);
        UpdateTypeEffectText(enemyTypeEffectText, enemyTypeCounts);
    }

    private void UpdateTypeEffectText(TMP_Text target, int[] typeCounts)
    {
        if (target == null)
        {
            print("type effect target is null");
            return;
        }

        string text = "";
        foreach (Type type in System.Enum.GetValues(typeof(Type)))
        {
            int typeIndex = (int)type;
            int count = 0;
            if (typeIndex < typeCounts.Length)
            {
                count = typeCounts[typeIndex];
            }
            if (count <= 0) continue;

            if (text.Length > 0) text += "\n";

            switch (type)
            {
                case Type.Flying:
                    text += "Flying: " + count + " (" + count*10 + "% chance to dodge)";
                    break;
                case Type.Land:
                    text += "Land: " + count + " (" + count*5 + "% chance to crit)";
                    break;
                case Type.Small:
                    text += "Small: " + count + " (+" + count + " dmg when <=50% health)";
                    break;
                case Type.Large:
                    text += "Large: " + count + " (+" + count + " max health)";
                    break;
            }
        }

        target.text = text;
    }
}
