using UnityEngine;

public class SpaceshipTrail : MonoBehaviour
{
    [SerializeField] private SpaceShip m_Spaceship;
    [SerializeField] private ParticleSystem m_ParticleSystem;

    private void Start()
    {
        m_ParticleSystem.Stop();
    }

    private void Update()
    {
        if (m_Spaceship.IsMoving() && !m_ParticleSystem.isPlaying)
        {
            m_ParticleSystem.Play();
        }
        if (!m_Spaceship.IsMoving() && m_ParticleSystem.isPlaying)
        {
            m_ParticleSystem.Stop();
        }
    }
}