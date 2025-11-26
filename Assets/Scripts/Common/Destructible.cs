using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Destructible : Entity
{
    [SerializeField] private bool m_Indestructible;
    [SerializeField][Min(0)] private float m_HitPoints;
    [SerializeField] private int m_TeamId;
    [SerializeField][Min(0)] private int m_ScoreValue;

    [SerializeField] private UnityEvent m_EventOnDeath;

    private float m_CurrentHitPoints;

    public bool IsIndestructible => m_Indestructible;
    public float MaxHitPoints => m_HitPoints;
    public float HitPoints => m_CurrentHitPoints;
    public int TeamId => m_TeamId;
    public int ScoreValue => m_ScoreValue;
    public UnityEvent EventOnDeath => m_EventOnDeath;

    protected virtual void Start()
    {
        m_CurrentHitPoints = m_HitPoints;
    }

    protected virtual void OnDeath()
    {
        Destroy(gameObject);
        m_EventOnDeath?.Invoke();
    }

    public void ApplyDamage(int damage)
    {
        if (m_Indestructible) return;

        m_CurrentHitPoints -= damage;

        if (m_CurrentHitPoints <= 0)
        {
            OnDeath();
        }
    }

    public void SetIndestructible(bool value)
    {
        m_Indestructible = value;
    }

    private static HashSet<Destructible> m_AllDestructibles;
    public static IReadOnlyCollection<Destructible> AllDestructibles => m_AllDestructibles;

    private static int m_TeamIdNeutral = -1;
    public static int TeamIdNeutral => m_TeamIdNeutral;

    protected virtual void OnEnable()
    {
        if (m_AllDestructibles == null)
        {
            m_AllDestructibles = new HashSet<Destructible>();
        }

        m_AllDestructibles.Add(this);
    }

    protected virtual void OnDestroy()
    {
        m_AllDestructibles.Remove(this);
    }
}