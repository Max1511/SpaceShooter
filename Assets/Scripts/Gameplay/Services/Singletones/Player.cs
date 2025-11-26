using System.Collections;
using UnityEngine;

public class Player : SingletonBase<Player>
{
    public static SpaceShip SelectedSpaceShipPrefab;

    [SerializeField] private int m_LivesNumber;
    [SerializeField] private SpaceShip m_PlayerSpaceshipPrefab;

    private CameraControl m_CameraControl;
    private SpaceshipController m_SpaceshipController;
    private Transform m_SpawnPoint;

    private int m_Score;
    private int m_KillsNumber;
    private SpaceShip m_Spaceship;

    public int Score => m_Score;
    public int KillsNumber => m_KillsNumber;
    public int LivesNumber => m_LivesNumber;

    public SpaceShip ActiveShip => m_Spaceship;
    public CameraControl CameraControl => m_CameraControl;

    public SpaceShip SpaceShip
    {
        get
        {
            if (SelectedSpaceShipPrefab == null)
            {
                return m_PlayerSpaceshipPrefab;
            }
            return SelectedSpaceShipPrefab;
        }
    }

    private void Start()
    {
        Respawn();
    }

    private void OnShipDeath()
    {
        m_LivesNumber--;

        if (m_LivesNumber > 0)
        {
            StartCoroutine(WaitRespawn());
        }
    }

    private IEnumerator WaitRespawn()
    {
        yield return new WaitForSeconds(2f);

        Respawn();
    }

    public void Construct(CameraControl cameraControl, SpaceshipController spaceshipController, Transform spawnPoint)
    {
        m_CameraControl = cameraControl;
        m_SpaceshipController = spaceshipController;
        m_SpawnPoint = spawnPoint;
    }

    public void Respawn()
    {
        m_Spaceship = Instantiate(SpaceShip, m_SpawnPoint.position, Quaternion.identity);

        m_CameraControl.SetTarget(m_Spaceship.transform);
        m_SpaceshipController.SetTargetSpaceship(m_Spaceship);
        m_Spaceship.EventOnDeath.AddListener(OnShipDeath);
    }

    public void AddKill()
    {
        m_KillsNumber++;
    }

    public void AddScore(int score)
    {
        m_Score += score;
    }
}