using UnityEngine;

public class Projectile : Entity
{
    [SerializeField] private float m_Velocity;
    [SerializeField] private float m_Lifetime;
    [SerializeField] private int m_Damage;
    [SerializeField] private ImpactEffect m_ImpactEffectPrefab;

    [SerializeField] private Destructible m_Parent;

    private float m_Timer;

    public void SetParent(Destructible parent)
    {
        m_Parent = parent;
    }

    private void Update()
    {
        float stepLength = Time.deltaTime * m_Velocity;
        Vector2 step = transform.up * stepLength;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.up, stepLength);

        if (hit)
        {
            Destructible destructible = hit.collider.transform.root.GetComponent<Destructible>();

            if (destructible != null && destructible != m_Parent)
            {
                destructible.ApplyDamage(m_Damage);

                if (m_Parent == Player.Instance.ActiveShip)
                {
                    Player.Instance.AddScore(destructible.ScoreValue);

                    if (destructible is SpaceShip)
                    {
                        if (destructible.HitPoints <= 0) Player.Instance.AddKill();
                    }
                }

                OnProjectileLifeEnd(hit.collider, hit.point);
            }
        }

        m_Timer += Time.deltaTime;
        if (m_Timer >= m_Lifetime)
        {
            Destroy(gameObject);
        }

        transform.position += new Vector3(step.x, step.y, 0);
    }

    private void OnProjectileLifeEnd(Collider2D collider, Vector2 position)
    {
        Destroy(gameObject);
    }
}