using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelController : SingletonBase<LevelController>
{
    private const string MainMenuSceneName = "Main Menu";

    [SerializeField] private LevelCondition[] m_Conditions;
    [SerializeField] private LevelProperties m_LevelProperties;

    public event UnityAction LevelPassed;
    public event UnityAction LevelLost;

    private bool m_IsLevelCompleted;
    private float m_GameplayTime;

    public bool HasNextLevel => m_LevelProperties.NextLevel != null;
    public float GameplayTime => m_GameplayTime;

    private void Start()
    {
        Time.timeScale = 1;
        m_GameplayTime = 0;
    }

    private void Update()
    {
        if (!m_IsLevelCompleted)
        {
            m_GameplayTime += Time.deltaTime;
            CheckLevelConditions();
        }

        if (Player.Instance.LivesNumber == 0)
        {
            Lose();
        }
    }

    private void CheckLevelConditions()
    {
        int numCompleted = 0;

        for (int i = 0; i < m_Conditions.Length; i++)
        {
            if (m_Conditions[i].IsCompleted)
            {
                numCompleted++;
            }
        }

        if (numCompleted == m_Conditions.Length)
        {
            m_IsLevelCompleted = true;
            Pass();
        }
    }

    private void Lose()
    {
        LevelLost?.Invoke();
        Time.timeScale = 0;
    }

    private void Pass()
    {
        LevelPassed?.Invoke();
        Time.timeScale = 0;
    }

    public void LoadNext()
    {
        if (HasNextLevel)
        {
            SceneManager.LoadScene(m_LevelProperties.NextLevel.SceneName);
        }
        else
        {
            SceneManager.LoadScene(MainMenuSceneName);
        }
    }
    
    public void Restart()
    {
        SceneManager.LoadScene(m_LevelProperties.SceneName);
    }
}