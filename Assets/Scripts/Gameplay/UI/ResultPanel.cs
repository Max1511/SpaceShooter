using TMPro;
using UnityEngine;

public class ResultPanel : MonoBehaviour
{
    private const string PassedText = "Passed";
    private const string NextText = "Next";
    private const string MainMenuText = "Main Menu";
    private const string LoseText = "Lose";
    private const string RestartText = "Restart";
    private const string ScoreText = "Score";
    private const string KillsText = "Kills";
    private const string TimeText = "Time";

    [SerializeField] private TMP_Text m_KillsTextAsset;
    [SerializeField] private TMP_Text m_ScoreTextAsset;
    [SerializeField] private TMP_Text m_TimeTextAsset;
    [SerializeField] private TMP_Text m_ResultTextAsset;
    [SerializeField] private TMP_Text m_ButtonNextTextAsset;

    private bool m_LevelPassed = false;

    private void Start()
    {
        gameObject.SetActive(false);
        LevelController.Instance.LevelLost += OnLevelLost;
        LevelController.Instance.LevelPassed += OnLevelPassed;
    }

    private void OnDestroy()
    {
        LevelController.Instance.LevelLost -= OnLevelLost;
        LevelController.Instance.LevelPassed -= OnLevelPassed;
    }

    private void OnLevelPassed()
    {
        gameObject.SetActive(true);

        m_LevelPassed = true;

        FillLevelStatistics();

        m_ResultTextAsset.text = PassedText;

        if (LevelController.Instance.HasNextLevel)
        {
            m_ButtonNextTextAsset.text = NextText;
        }
        else
        {
            m_ButtonNextTextAsset.text = MainMenuText;
        }
    }

    private void OnLevelLost()
    {
        gameObject.SetActive(true);

        m_ResultTextAsset.text = LoseText;
        m_ButtonNextTextAsset.text = RestartText;
    }

    private void FillLevelStatistics()
    {
        m_KillsTextAsset.text = $"{KillsText}: {Player.Instance.KillsNumber}";
        m_ScoreTextAsset.text = $"{ScoreText}: {Player.Instance.Score}";
        m_TimeTextAsset.text = $"{TimeText}: {LevelController.Instance.GameplayTime.ToString("f0")}";
    }
    
    public void OnButtonNextAction()
    {
        gameObject.SetActive(false);

        if (m_LevelPassed)
        {
            LevelController.Instance.LoadNext();
        }
        else
        {
            LevelController.Instance.Restart();
        }
    }
}