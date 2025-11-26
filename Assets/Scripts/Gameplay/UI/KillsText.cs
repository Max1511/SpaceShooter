using TMPro;
using UnityEngine;

public class KillsText : MonoBehaviour
{
    [SerializeField] private TMP_Text m_TextAsset;

    private int lastKillsPoints;

    private void Update()
    {
        int kills = Player.Instance.KillsNumber;

        if (kills != lastKillsPoints)
        {
            m_TextAsset.text = $"Kills: {kills}";
            lastKillsPoints = kills;
        }
    }
}
