using TMPro;
using UnityEngine;
using System.Collections;

public class CombatUI : MonoBehaviour
{
    [SerializeField] private TMP_Text currentWaveText;
    [SerializeField] private TMP_Text playerTypeEffectText;
    [SerializeField] private TMP_Text enemyTypeEffectText;

    [SerializeField] private RectTransform GameStartTextRect;
    [SerializeField] private Vector2 textStartPosition;
    [SerializeField] private Vector2 textEndPosition;
    private float startTextFlyInDuration = 0.4f;
    private float startTextScreenDuration = 0.75f;
    private float startTextFlyOutDuration = 0.175f;

    public void UpdateWaveUI(int currentWave)
    {
        if (currentWaveText == null)
        {
            print("currentWaveText is null");
            return;
        }

        currentWaveText.text = "Current wave: "+currentWave+"/5";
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

    // starts off-screen, flies in, holds, then flies out
    public IEnumerator StartGamePopup()
    {
        if (GameStartTextRect == null) yield break;
        
        GameStartTextRect.anchoredPosition = textStartPosition; // just in case
        yield return MovePopup(textStartPosition, textEndPosition, startTextFlyInDuration); // fly in
        yield return new WaitForSeconds(startTextScreenDuration); // hold on screen
        yield return MovePopup(textEndPosition, textStartPosition, startTextFlyOutDuration); // fly out
    }

    private IEnumerator MovePopup(Vector2 from, Vector2 to, float flyDuration)
    {
        float elapsed = 0f;
        while (elapsed < flyDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / flyDuration); // progress % - time/total duration
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress); //  makes smooth movement - s curve
            GameStartTextRect.anchoredPosition = Vector2.Lerp(from, to, smoothProgress); // flies in at rate based on progress %
            yield return null;
        }

        GameStartTextRect.anchoredPosition = to; // lock it in at the end of duration
    }
}
