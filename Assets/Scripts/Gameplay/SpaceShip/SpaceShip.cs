using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class SpaceShip : Destructible
{
    [Header("Movement")]
    [SerializeField] private float m_Mass;
    [SerializeField] private float m_Thrust;
    [SerializeField] private float m_Mobility;
    [SerializeField] private float m_MaxLinearVelocity;
    [SerializeField] private float m_MaxAngularVelocity;

    [Header("Sprite")]
    [SerializeField] private SpriteRenderer m_SpriteRenderer;

    [Header("Turret")]
    [SerializeField] private Turret[] m_Turrets;

    [Header("Parameters")]
    [SerializeField] private int m_MaxEnergy;
    [SerializeField] private int m_MaxAmmo;
    [SerializeField] private int m_EnergyRegenPerSecond;

    [Header("Prefab")]
    [SerializeField] private GameObject m_ExplosionPrefab;

    private Rigidbody2D m_Rigidbody;
    private Vector2 m_PreviousVelocity;

    private float m_PrimaryEnergy;
    private float m_SecondaryAmmo;

    public float ThrustControl { get; set; }
    public float TorqueControl { get; set; }

    public float Speed => m_MaxLinearVelocity;
    public Sprite PreviewImage => m_SpriteRenderer.sprite;

    public bool IsMoving()
    {
        if (m_Rigidbody == null) return false;

        if (m_Rigidbody.linearVelocity.magnitude >= m_PreviousVelocity.magnitude && m_Rigidbody.linearVelocity.magnitude != 0)
        {
            return true;
        }
        return false;
    }

    public void Fire(TurretMode mode)
    {
        for (int i = 0; i < m_Turrets.Length; i++)
        {
            if (m_Turrets[i].Mode == mode)
            {
                m_Turrets[i].Fire();
            }
        }
    }

    public void AddEnergy(int energy)
    {
        m_PrimaryEnergy = Mathf.Clamp(m_PrimaryEnergy + energy, 0, m_MaxEnergy);
    }

    public void AddAmmo(int ammo)
    {
        m_SecondaryAmmo = Mathf.Clamp(m_SecondaryAmmo + ammo, 0, m_MaxAmmo);
    }

    public bool UseAmmo(int count)
    {
        if (count == 0) return true;

        if (m_SecondaryAmmo >= count)
        {
            m_SecondaryAmmo -= count;
            return true;
        }

        return false;
    }

    public bool UseEnergy(int count)
    {
        if (count == 0) return true;

        if (m_PrimaryEnergy >= count)
        {
            m_PrimaryEnergy -= count;
            return true;
        }

        return false;
    }

    public void AssignWeapon(TurretProperties turretProperties)
    {
        for (int i = 0; i < m_Turrets.Length; i++)
        {
            m_Turrets[i].AssignLoadout(turretProperties);
        }
    }

    public void ChangeSpeed(float speed)
    {
        m_MaxLinearVelocity = speed;
    }
    
    public void AddTemporaryPowerup(int duration, UnityAction backAction)
    {
        var component = gameObject.AddComponent<SpaceShipPowerupTimer>();
        component.Duration = duration;
        component.BackAction = backAction;
    }

    private void Awake()
    {
        EventOnDeath.AddListener(Explosion);
    }

    protected override void Start()
    {
        base.Start();

        m_Rigidbody = GetComponent<Rigidbody2D>();
        m_Rigidbody.mass = m_Mass;
        m_Rigidbody.inertia = 1;

        InitOffence();
    }

    private void InitOffence()
    {
        m_PrimaryEnergy = m_MaxEnergy;
        m_SecondaryAmmo = m_MaxAmmo;
    }

    private void FixedUpdate()
    {
        UpdateRigidbody();
        EnegryRegen();
    }

    private void UpdateRigidbody()
    {
        m_PreviousVelocity = m_Rigidbody.linearVelocity;

        m_Rigidbody.AddForce(m_Thrust * ThrustControl * transform.up * Time.fixedDeltaTime, ForceMode2D.Force);
        m_Rigidbody.AddForce(-m_Rigidbody.linearVelocity * (m_Thrust / m_MaxLinearVelocity) * Time.fixedDeltaTime, ForceMode2D.Force);
        m_Rigidbody.AddTorque(TorqueControl * m_Mobility * Time.fixedDeltaTime, ForceMode2D.Force);
        m_Rigidbody.AddTorque(-m_Rigidbody.angularVelocity * (m_Mobility / m_MaxAngularVelocity) * Time.fixedDeltaTime, ForceMode2D.Force);
    }

    private void Explosion()
    {
        Instantiate(m_ExplosionPrefab, transform.position, Quaternion.identity);
    }

    private void EnegryRegen()
    {
        m_PrimaryEnergy += (float)m_EnergyRegenPerSecond * Time.fixedDeltaTime;
        m_PrimaryEnergy = Mathf.Clamp(m_PrimaryEnergy, 0, m_MaxEnergy);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
        EventOnDeath.RemoveListener(Explosion);
    }
}
