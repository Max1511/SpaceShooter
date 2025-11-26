using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField] private Image m_JoystickBack;
    [SerializeField] private Image m_JoystickHandle;

    public Vector3 Value { get; private set; }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position = Vector2.zero;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(m_JoystickBack.rectTransform, eventData.position, eventData.pressEventCamera, out position);

        position.x = position.x / m_JoystickBack.rectTransform.sizeDelta.x;
        position.y = position.y / m_JoystickBack.rectTransform.sizeDelta.y;

        position.x = position.x * 2;
        position.y = position.y * 2;

        Value = new Vector3(position.x, position.y, 0);

        if (Value.magnitude > 1)
        {
            Value = Value.normalized;
        }

        float offsetX = m_JoystickBack.rectTransform.sizeDelta.x / 2 - m_JoystickHandle.rectTransform.sizeDelta.x / 2;
        float offsetY = m_JoystickBack.rectTransform.sizeDelta.y / 2 - m_JoystickHandle.rectTransform.sizeDelta.y / 2;

        m_JoystickHandle.rectTransform.anchoredPosition = new Vector2(Value.x * offsetX, Value.y * offsetY);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Value = Vector3.zero;
        m_JoystickHandle.rectTransform.anchoredPosition = Vector3.zero;
    }
}