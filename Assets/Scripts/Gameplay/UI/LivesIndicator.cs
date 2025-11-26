using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LivesIndicator : MonoBehaviour
{
    [SerializeField] private TMP_Text m_TextAsset;
    [SerializeField] private Image m_Icon;

    private int lastLivesNumber;

    private void Start()
    {
        m_Icon.sprite = Player.Instance.ActiveShip.PreviewImage;
    }

    private void Update()
    {
        int livesNumber = Player.Instance.LivesNumber;

        if (livesNumber != lastLivesNumber)
        {
            m_TextAsset.text = $"{livesNumber}";
            lastLivesNumber = livesNumber;
        }
    }
}