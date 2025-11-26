using UnityEngine;

public class EntitySpawnerDebris : MonoBehaviour
{
    [SerializeField] private Destructible[] m_DebrisPrefabs;
    [SerializeField] private CircleArea m_Area;
    [SerializeField] private SpawnMode m_SpawnMode;
    [SerializeField] private int m_NumDebris;
    [SerializeField] private float m_RespawnTime;
    [SerializeField] private float m_RandomSpeed;

    private float m_Timer;

    private void Start()
    {
        if (m_SpawnMode == SpawnMode.Start)
        {
            SpawnDebris();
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
            SpawnDebris();
            m_Timer = m_RespawnTime;
        }
    }

    public void SpawnDebris()
    {
        for (int i = 0; i < m_NumDebris; i++)
        {
            SpawnOneDebris();
        }
    }

    private void SpawnOneDebris()
    {
        int index = Random.Range(0, m_DebrisPrefabs.Length);
        Vector2 position = m_Area.GetRandomInsideZone();

        Collider2D hit = Physics2D.OverlapCircle(position, 1);

        if (hit != null)
        {
            return;
        }

        GameObject instance = Instantiate(m_DebrisPrefabs[index].gameObject);

        instance.transform.position = position;
        instance.GetComponent<Destructible>().EventOnDeath.AddListener(OnDebrisDead);

        Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();

        if (rb != null && m_RandomSpeed > 0)
        {
            rb.linearVelocity = Random.insideUnitCircle * m_RandomSpeed;
        }
    }
    
    private void OnDebrisDead()
    {
        SpawnOneDebris();
    }
}