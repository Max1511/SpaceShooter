using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private CameraControl m_CameraPrefab;
    [SerializeField] private Player m_PlayerPrefab;
    [SerializeField] private SpaceshipController m_SpaceshipControllerPrefab;
    [SerializeField] private VirtualGamepad m_VirtualGamepadPrefab;

    [Header("Transform")]
    [SerializeField] private Transform m_SpawnPoint;

    public Player Spawn()
    {
        CameraControl cameraControl = Instantiate(m_CameraPrefab);
        Player player = Instantiate(m_PlayerPrefab);
        SpaceshipController spaceshipController = Instantiate(m_SpaceshipControllerPrefab);
        VirtualGamepad virtualGamepad = Instantiate(m_VirtualGamepadPrefab);

        spaceshipController.Construct(virtualGamepad);
        player.Construct(cameraControl, spaceshipController, m_SpawnPoint);

        return player;
    }
}
