using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class RoleController : MonoBehaviour
{
    [SerializeField] private Image m_Background;

    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_TypeText;

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_IsHidden ? "Hidden" : "Public";
    }
}