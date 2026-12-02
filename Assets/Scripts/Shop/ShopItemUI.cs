using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class ShopItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Monster Information")]
    public CharacterData characterData;

    [Header("Ability Information")]
    public AbilityData abilityData;
    
    [Header("Hover Effect")]
    [SerializeField] private float hoverScale = 1.2f;
    [SerializeField] private float hoverSpeed = 10f;
    [SerializeField] private Color hoverColor =
        new Color(1f, 0.85f, 0.9f, 1f);

    private Vector3 m_originalScale;
    private Vector3 m_targetScale;
    private Image m_monsterImage;
    private Outline m_outline;
    
    private Button m_button;
    private ShopManager m_shopManager;

    void Start()
    {
        m_monsterImage = GetComponent<Image>();
        m_originalScale = transform.localScale;
        m_targetScale = m_originalScale;
        
        m_outline = GetComponent<Outline>();
        
        m_button = GetComponent<Button>();
        m_shopManager = FindFirstObjectByType<ShopManager>();

        if (m_shopManager == null)
        {
            Debug.LogError("Missing ShopManager!");
            return;
        }

        if (characterData != null)
        {
            if (characterData.characterSprite != null)
            {
                GetComponent<Image>().sprite =
                    characterData.characterSprite;
            }

            m_button.onClick.AddListener(SelectMonster);
        }
        else if (abilityData != null)
        {
            if (abilityData.abilitySprite != null)
            {
                GetComponent<Image>().sprite =
                    abilityData.abilitySprite;
            }

            m_button.onClick.AddListener(SelectAbility);
        }
        else
        {
            Debug.LogError("Missing CharacterData or AbilityData!");
        }
    }

    void SelectMonster()
    {
        m_shopManager.SelectMonster(characterData);
    }

    void SelectAbility()
    {
        m_shopManager.SelectAbility(abilityData);
    }

    public void TestClick()
    {
        Debug.Log("Button is working");
    }

    public void OnStartCombatClicked()
    {
        GameManager.Instance.StartCombat();
    }
    
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        m_targetScale = m_originalScale * hoverScale;

        if (m_monsterImage != null)
        {
            m_monsterImage.color = hoverColor;
        }

        if (m_outline != null)
        {
            m_outline.enabled = true;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_targetScale = m_originalScale;

        if (m_monsterImage != null)
        {
            m_monsterImage.color = Color.white;
        }
        
        if (m_outline != null)
        {
            m_outline.enabled = false;
        }
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            m_targetScale,
            Time.deltaTime * hoverSpeed
        );
    }

}