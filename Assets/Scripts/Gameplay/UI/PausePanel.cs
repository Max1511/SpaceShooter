using UnityEngine;
using UnityEngine.SceneManagement;

public class PausePanel : MonoBehaviour
{
    [SerializeField] private GameObject m_Panel;

    private void Start()
    {
        m_Panel.SetActive(false);
        Time.timeScale = 1;
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (m_Panel.activeInHierarchy)
            {
                Hide();
                return;
            }
            Show();
        }
    }

    public void Show()
    {
        m_Panel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Hide()
    {
        m_Panel.SetActive(false);
        Time.timeScale = 1;
    }
    
    public void LoadMenu()
    {
        m_Panel.SetActive(false);
        Time.timeScale = 1;

        SceneManager.LoadScene(0);
    }
}
