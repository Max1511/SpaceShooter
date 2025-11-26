using UnityEngine;

public class CollisionDamageApplicator : MonoBehaviour
{
    public static string IgnoreTag = "WorldBoundary";

    [SerializeField] private float m_VelocityDamageModiffier;
    [SerializeField] private float m_DamageConstant;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == IgnoreTag)
            return;

        var destructable = transform.root.GetComponent<Destructible>();

        if (destructable != null)
        {
            destructable.ApplyDamage((int) m_DamageConstant + (int) (m_VelocityDamageModiffier * collision.relativeVelocity.magnitude));
        }
    }
}
