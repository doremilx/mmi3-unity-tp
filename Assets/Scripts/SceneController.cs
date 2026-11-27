using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private int m_SceneIndex = 0;
    public void LoadScene()
    {
        SceneManager.LoadScene(m_SceneIndex);
    }
}
