using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private SpaceShip m_Spaceship;
    [SerializeField] private TurretMode m_Mode;
    public TurretMode Mode => m_Mode;

    [SerializeField] private TurretProperties m_TurretProperties;

    private float m_RefireTimer;

    public bool CanFire => m_RefireTimer <= 0;

    private void Update()
    {
        if (m_RefireTimer > 0)
        {
            m_RefireTimer -= Time.deltaTime;
        }
    }

    // Public API

    public void Fire()
    {
        if (m_TurretProperties == null) return;

        if (m_RefireTimer > 0) return;

        if (m_Spaceship.UseEnergy(m_TurretProperties.EnergyUsage) == false)
        {
            return;
        }

        if (m_Spaceship.UseAmmo(m_TurretProperties.AmmoUsage) == false)
        {
            return;
        }

        Projectile projectile = Instantiate(m_TurretProperties.ProjectilePrefab, transform.position, Quaternion.identity)
            .GetComponent<Projectile>();
        projectile.SetParent(m_Spaceship);
        projectile.transform.up = transform.up;

        m_RefireTimer = m_TurretProperties.RateOfFire;

        // Sound
    }

    public void AssignLoadout(TurretProperties props)
    {
        if (m_Mode != props.Mode) return;

        m_RefireTimer = 0;
        m_TurretProperties = props;
    }
}
