using UnityEngine;

public class WayPoint : MonoBehaviour
{
    [SerializeField] private WayPoint m_NextPoint;
    public WayPoint NextPoint => m_NextPoint;

#if UNITY_EDITOR
    private static readonly Color GizmoColor = Color.red;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = GizmoColor;
        Gizmos.DrawSphere(transform.position, 0.25f);
    }
#endif
}