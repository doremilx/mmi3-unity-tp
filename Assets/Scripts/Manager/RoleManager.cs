using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoleManager : MonoBehaviour
{
    [SerializeField] private Role[] m_Roles;
    [SerializeField] private RoleController m_RoleControllerPrefab;
    [SerializeField] private Transform m_Root;

    public void Start()
    {
        foreach (Role role in m_Roles)
        {
            RoleController newRole =
            Instantiate<RoleController>(m_RoleControllerPrefab, Vector3.zero, Quaternion.identity, m_Root);
            newRole.Setup(role);
        }
    }
}