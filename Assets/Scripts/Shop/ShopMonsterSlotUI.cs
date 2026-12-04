
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class ShopMonsterSlotUI : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI")]
    public Image monsterImage;

    [Header("Hover Effect")]
    public float hoverScale = 1.2f;
    public float hoverSpeed = 10f;

    private CharacterData m_monster;
    private ShopRoundManager m_shopRoundManager;
    private Button m_button;
    private Outline m_outline;

    private Vector3 m_normalScale;
    private Vector3 m_targetScale;

    public CharacterData Monster => m_monster;

    void Awake()
    {
        m_button = GetComponent<Button>();
        m_button.onClick.AddListener(SelectMonster);

        if (monsterImage != null)
        {
            m_normalScale = monsterImage.rectTransform.localScale;
            m_targetScale = m_normalScale;

            m_outline = monsterImage.GetComponent<Outline>();

            if (m_outline != null)
            {
                m_outline.effectColor = Color.yellow;
                m_outline.effectDistance = new Vector2(2, -2);
                m_outline.enabled = false;
            }
        }
    }

    public void Initialize(ShopRoundManager manager)
    {
        m_shopRoundManager = manager;
    }

    public void SetMonster(CharacterData monster)
    {
        m_monster = monster;

        // Show sprite if there is a monster
        if (monsterImage != null)
        {
            monsterImage.sprite =
                monster != null ? monster.characterSprite : null;

            monsterImage.enabled =
                monster != null && monster.characterSprite != null;

            monsterImage.rectTransform.localScale = m_normalScale;
            m_targetScale = m_normalScale;
        }

        // Disable clicking when the slot is empty
        m_button.interactable = monster != null;

        if (m_outline != null)
            m_outline.enabled = false;
    }

    void SelectMonster()
    {
        if (m_monster == null || m_shopRoundManager == null)
            return;

        m_shopRoundManager.SelectMonster(m_monster);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (m_monster == null)
            return;

        m_targetScale = m_normalScale * hoverScale;

        if (m_outline != null)
            m_outline.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_targetScale = m_normalScale;

        if (m_outline != null)
            m_outline.enabled = false;
    }

    void Update()
    {
        if (monsterImage == null)
            return;

        monsterImage.rectTransform.localScale = Vector3.Lerp(
            monsterImage.rectTransform.localScale,
            m_targetScale,
            Time.deltaTime * hoverSpeed
        );
    }
}
