using UnityEngine;

public enum SpawnMode
{
    Start, Loop, Handle
}

public class EntitySpawner : MonoBehaviour
{
    [SerializeField] private Entity[] m_EntityPrefabs;
    [SerializeField] private CircleArea m_Area;
    [SerializeField] private SpawnMode m_SpawnMode;
    [SerializeField] private int m_NumSpawns;
    [SerializeField] private float m_RespawnTime;
    private float m_Timer;

    [Header("Point Patrol for Spaceships")]
    [SerializeField] private AIPointPatrol m_PointPatrol;

    private void Start()
    {
        if (m_SpawnMode == SpawnMode.Start)
        {
            SpawnEntities();
        }

        m_Timer = m_RespawnTime;
    }

    private void Update()
    {
        if (m_Timer > 0)
        {
            m_Timer -= Time.deltaTime;
        }

        if (m_SpawnMode == SpawnMode.Loop && m_Timer < 0)
        {
            SpawnEntities();
            m_Timer = m_RespawnTime;
        }
    }

    public void SpawnEntities()
    {
        for (int i = 0; i < m_NumSpawns; i++)
        {
            int index = Random.Range(0, m_EntityPrefabs.Length);
            Vector2 position = m_Area.GetRandomInsideZone();

            Collider2D hit = Physics2D.OverlapCircle(position, 1);

            if (hit != null)
            {
                return;
            }

            GameObject instance = Instantiate(m_EntityPrefabs[index].gameObject);
            instance.transform.position = position;

            AIController aIController = instance.GetComponent<AIController>();

            if (aIController != null)
            {
                aIController.SetPatrolBehaviour(m_PointPatrol);
            }
        }
    }
}