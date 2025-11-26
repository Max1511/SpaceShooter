using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionButton : MonoBehaviour
{
    [SerializeField] private LevelProperties m_LevelProperties;
    [SerializeField] private TMP_Text m_LevelName;

    private void Start()
    {
        m_LevelName.text = m_LevelProperties.SceneName;
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene(m_LevelProperties.SceneName);
    }
}