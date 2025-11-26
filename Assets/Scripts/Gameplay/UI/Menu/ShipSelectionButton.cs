using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShipSelectionButton : MonoBehaviour
{
    [Header("Menu Component")]
    [SerializeField] private MenuManager m_Menu;

    [Header("Ship Component")]
    [SerializeField] private SpaceShip m_Prefab;
    [SerializeField] private TMP_Text m_ShipName;
    [SerializeField] private Image m_Preview;

    private void Start()
    {
        if (m_Prefab == null) return;
        m_ShipName.text = m_Prefab.Nickname;
        m_Preview.sprite = m_Prefab.PreviewImage;
    }

    public void Select()
    {
        Player.SelectedSpaceShipPrefab = m_Prefab;
        m_Menu.OpenMenuPanel();
    }
}
