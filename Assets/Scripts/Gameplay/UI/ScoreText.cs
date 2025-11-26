using TMPro;
using UnityEngine;

public class ScoreText : MonoBehaviour
{
    [SerializeField] private TMP_Text m_TextAsset;

    private int lastScorePoints;

    private void Update()
    {
        int score = Player.Instance.Score;

        if (score != lastScorePoints)
        {
            m_TextAsset.text = $"Score: {score}";
            lastScorePoints = score;
        }
    }
}
