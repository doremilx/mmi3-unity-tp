using TMPro;
using UnityEngine.UI;
using UnityEngine;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role : ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    public bool m_IsMan = false;
    public Sprite m_Icon;



}