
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
    [SerializeField] private float hoverScale = 1.5f;
    [SerializeField] private float hoverSpeed = 10f;
    [SerializeField] private Color hoverColor =
        new Color(1f, 0.85f, 0.9f, 1f);

    private CharacterData m_monster;
    private ShopRoundManager m_shopRoundManager;
    private Button m_button;
    private Outline m_outline;

    private Vector3 m_originalScale;
    private Vector3 m_targetScale;

    public CharacterData Monster => m_monster;

    void Awake()
    {
        m_button = GetComponent<Button>();
        m_button.onClick.AddListener(SelectMonster);

        if (monsterImage != null)
        {
            m_originalScale = monsterImage.rectTransform.localScale;
            m_targetScale = m_originalScale;

            m_outline = monsterImage.GetComponent<Outline>();

            if (m_outline != null)
                m_outline.enabled = false;
        }
    }

    public void Initialize(ShopRoundManager manager)
    {
        m_shopRoundManager = manager;
    }

    public void SetMonster(CharacterData monster)
    {
        m_monster = monster;

        if (monsterImage != null)
        {
            monsterImage.sprite =
                monster != null ? monster.characterSprite : null;

            monsterImage.enabled =
                monster != null && monster.characterSprite != null;

            monsterImage.color = Color.white;

            monsterImage.rectTransform.localScale = m_originalScale;
            m_targetScale = m_originalScale;
        }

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

        m_targetScale = m_originalScale * hoverScale;

        // Apply original hover color
        if (monsterImage != null)
            monsterImage.color = hoverColor;

        // Enable outline
        if (m_outline != null)
            m_outline.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_targetScale = m_originalScale;

        // Restore original color
        if (monsterImage != null)
            monsterImage.color = Color.white;

        // Disable outline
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
