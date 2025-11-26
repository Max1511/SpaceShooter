using UnityEngine;

public class SpaceshipController : MonoBehaviour
{
    public enum ControlMode
    {
        Keyboard,
        Joystick
    }

    [SerializeField] private ControlMode m_ControlMode = ControlMode.Keyboard;

    private SpaceShip m_Spaceship;
    private VirtualGamepad m_VirtualGamepad;

    public void SetTargetSpaceship(SpaceShip spaceShip) => m_Spaceship = spaceShip;

    private void Start()
    {
        if (Application.isMobilePlatform || m_ControlMode == ControlMode.Joystick)
        {
            m_ControlMode = ControlMode.Joystick;
            m_VirtualGamepad.VirtualJoystick.gameObject.SetActive(true);
            m_VirtualGamepad.MobileFirePrimary.gameObject.SetActive(true);
            m_VirtualGamepad.MobileFireSecondary.gameObject.SetActive(true);
        }
        else
        {
            m_VirtualGamepad.VirtualJoystick.gameObject.SetActive(false);
            m_VirtualGamepad.MobileFirePrimary.gameObject.SetActive(false);
            m_VirtualGamepad.MobileFireSecondary.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (m_Spaceship == null) return;

        if (m_ControlMode == ControlMode.Keyboard)
        {
            ControlKeyboard();
        }
        
        if (m_ControlMode == ControlMode.Joystick)
        {
            ControlMobile();
        }
    }

    private void ControlMobile()
    {
        Vector3 direction = m_VirtualGamepad.VirtualJoystick.Value;

        var dot = Vector2.Dot(direction, m_Spaceship.transform.up);
        var dot2 = Vector2.Dot(direction, m_Spaceship.transform.right);

        m_Spaceship.ThrustControl = Mathf.Max(0, dot);
        m_Spaceship.TorqueControl = -dot2;

        if (m_VirtualGamepad.MobileFirePrimary.IsHold)
        {
            m_Spaceship.Fire(TurretMode.Primary);
        }

        if (m_VirtualGamepad.MobileFireSecondary.IsHold)
        {
            m_Spaceship.Fire(TurretMode.Secondary);
        }
    }
    
    private void ControlKeyboard()
    {
        float thrust = 0;
        float torque = 0;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            thrust = 1.0f;

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            thrust = -1.0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            torque = 1.0f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            torque = -1.0f;

        m_Spaceship.ThrustControl = thrust;
        m_Spaceship.TorqueControl = torque;

        if (Input.GetMouseButton(0))
        {
            m_Spaceship.Fire(TurretMode.Primary);
        }

        if (Input.GetMouseButton(1))
        {
            m_Spaceship.Fire(TurretMode.Secondary);
        }
    }

    public void Construct(VirtualGamepad virtualGamepad)
    {
        m_VirtualGamepad = virtualGamepad;
    }
}