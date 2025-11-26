using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject selectLevelPanel;
    [SerializeField] private GameObject selectShipPanel;

    private GameObject currentPanel;

    private void Start()
    {
        OpenMenuPanel();
    }

    public void OpenMenuPanel()
    {
        currentPanel?.SetActive(false);
        mainPanel.SetActive(true);

        currentPanel = mainPanel;
    }

    public void OpenSlectLevelPanel()
    {
        currentPanel?.SetActive(false);
        selectLevelPanel.SetActive(true);

        currentPanel = selectLevelPanel;
    }

    public void OpenSlectShipPanel()
    {
        currentPanel?.SetActive(false);
        selectShipPanel.SetActive(true);

        currentPanel = selectShipPanel;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
