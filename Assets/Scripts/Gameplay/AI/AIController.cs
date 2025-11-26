using UnityEngine;

public class AIController : MonoBehaviour
{
    public enum AIBehaviour
    {
        Null, Patrol, Way
    }

    [SerializeField] private AIBehaviour m_AIBehaviour;
    [SerializeField] private AIPointPatrol m_PointPatrol;

    [Range(0.0f, 1.0f)]
    [SerializeField] private float m_NavigationLinear;

    [Range(0.0f, 1.0f)]
    [SerializeField] private float m_NavigationAngular;

    [SerializeField] private float m_RandomSelectMovePointTime;
    [SerializeField] private float m_FindNewTargetTime;
    [SerializeField] private float m_ShootDelay;
    [SerializeField] private float m_EvadeRayLength;

    [Header("Way Point")]
    [SerializeField] public WayPoint m_CurrentWayPoint;

    private SpaceShip m_SpaceShip;
    private Vector3 m_MovePosition;
    private Destructible m_SelectedTarget;

    private Timer m_RandomizeDirectionTimer;
    private Timer m_FireTimer;
    private Timer m_FindNewTargetTimer;

    private void Start()
    {
        m_SpaceShip = GetComponent<SpaceShip>();
        InitTimers();
    }

    private void Update()
    {
        UpdateTimers();
        UpdateAI();
    }

    private void UpdateAI()
    {
        if (m_AIBehaviour == AIBehaviour.Null)
        {
            return;
        }

        if (m_AIBehaviour == AIBehaviour.Patrol)
        {
            UpdateBehaviourPatrol();
        }

        if (m_AIBehaviour == AIBehaviour.Way)
        {
            UpdateBehaviourWay();
        }
    }

    private void UpdateBehaviourPatrol()
    {
        ActionFindNewMovePosition();
        ActionControlShip();
        ActionFindNewTarget();
        ActionFire();
        ActionEvadeCollision();
    }

    private void UpdateBehaviourWay()
    {
        ActionFindNewMovePosition();
        ActionControlShip();
    }

    private void ActionFindNewMovePosition()
    {
        if (m_AIBehaviour == AIBehaviour.Patrol)
        {
            if (m_SelectedTarget != null)
            {
                m_MovePosition = m_SelectedTarget.transform.position;
            }
            else
            {
                if (m_PointPatrol != null)
                {
                    bool isInsidePatrolZone = (m_PointPatrol.transform.position - transform.position).sqrMagnitude < m_PointPatrol.Radius * m_PointPatrol.Radius;

                    if (isInsidePatrolZone)
                    {
                        if (m_RandomizeDirectionTimer.IsFinished)
                        {
                            Vector3 newPoint = Random.onUnitSphere * m_PointPatrol.Radius + m_PointPatrol.transform.position;

                            m_MovePosition = newPoint;
                            m_RandomizeDirectionTimer.Start(m_RandomSelectMovePointTime);
                        }
                    }
                    else
                    {
                        m_MovePosition = m_PointPatrol.transform.position;
                    }
                }
            }
        }

        if (m_AIBehaviour == AIBehaviour.Way)
        {
            if (m_CurrentWayPoint != null)
            {
                m_MovePosition = m_CurrentWayPoint.transform.position;

                if (Vector2.Distance(m_MovePosition, transform.position) < 1 && m_CurrentWayPoint.NextPoint != null)
                {
                    m_CurrentWayPoint = m_CurrentWayPoint.NextPoint;
                }
            }
        }
    }

    private void ActionControlShip()
    {
        m_SpaceShip.ThrustControl = m_NavigationLinear;

        m_SpaceShip.TorqueControl = ComputeAliginTorqueNormalized(m_MovePosition, m_SpaceShip.transform) * m_NavigationAngular;
    }

    private const float MAX_ANGLE = 45;
    
    private static float ComputeAliginTorqueNormalized(Vector2 taregtPosition, Transform ship)
    {
        Vector2 localTargetPosition = ship.InverseTransformPoint(taregtPosition);

        float angle = Vector3.SignedAngle(localTargetPosition, Vector3.up, Vector3.forward);

        angle = Mathf.Clamp(angle, -MAX_ANGLE, MAX_ANGLE) / MAX_ANGLE;

        return -angle;
    }

    private void ActionFindNewTarget()
    {
        if (m_FindNewTargetTimer.IsFinished)
        {
            m_SelectedTarget = FindNearestDestructibleTarget();
            m_FindNewTargetTimer.Start(m_ShootDelay);
        }
    }

    private void ActionFire()
    {
        if (m_FireTimer.IsFinished)
        {
            m_SpaceShip.Fire(TurretMode.Primary);
            m_FireTimer.Start(m_ShootDelay);
        }
    }

    private Destructible FindNearestDestructibleTarget()
    {
        float maxDistance = float.MaxValue;

        Destructible potentialTarget = null;

        foreach (var destructible in Destructible.AllDestructibles)
        {
            if (destructible.TeamId == Destructible.TeamIdNeutral) continue;
            if (m_SpaceShip == null || destructible == null) continue;
            if (destructible.TeamId == m_SpaceShip.TeamId) continue;

            float distance = Vector2.Distance(m_SpaceShip.transform.position, destructible.transform.position);

            if (distance < maxDistance)
            {
                maxDistance = distance;
                potentialTarget = destructible;
            }
        }

        return potentialTarget;
    }

    private void ActionEvadeCollision()
    {
        if (Physics2D.Raycast(transform.position, transform.up, m_EvadeRayLength))
        {
            int randomSideIndex = Random.Range(0, 2);

            Vector3 side = transform.right;

            if (randomSideIndex == 1)
            {
                side = -transform.right;
            }

            m_MovePosition = transform.position + side * 100.0f;
        }
    }

    #region Timers
    
    private void InitTimers()
    {
        m_RandomizeDirectionTimer = new Timer(m_RandomSelectMovePointTime);
        m_FireTimer = new Timer(m_ShootDelay);
        m_FindNewTargetTimer = new Timer(m_FindNewTargetTime);
    }

    private void UpdateTimers()
    {
        m_RandomizeDirectionTimer.RemoveTime(Time.deltaTime);
        m_FireTimer.RemoveTime(Time.deltaTime);
        m_FindNewTargetTimer.RemoveTime(Time.deltaTime);
    }
    
    public void SetPatrolBehaviour(AIPointPatrol point)
    {
        m_AIBehaviour = AIBehaviour.Patrol;
        m_PointPatrol = point;
    }

    #endregion
}
