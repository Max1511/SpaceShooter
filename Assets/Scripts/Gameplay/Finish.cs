using UnityEngine;
using UnityEngine.Events;

public class Finish : MonoBehaviour
{
    [HideInInspector] public UnityEvent OnFinish;

    private bool m_IsOnFinish;
    public bool IsOnFinish => m_IsOnFinish;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.transform.root.gameObject == Player.Instance.ActiveShip) return;

        m_IsOnFinish = true;
        OnFinish?.Invoke();
    }
}