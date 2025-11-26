using UnityEngine;

public class PowerupStats : Powerup
{
    public enum EffectType
    {
        AddAmmo, AddEnergy, AddSpeed, SetInvulnerability
    }

    [SerializeField] private EffectType m_EffectType;
    [SerializeField] private float m_Value;

    protected override void OnPickedUp(SpaceShip ship)
    {
        if (m_EffectType == EffectType.AddEnergy)
        {
            ship.AddEnergy((int)m_Value);
        }

        if (m_EffectType == EffectType.AddAmmo)
        {
            ship.AddAmmo((int)m_Value);
        }

        if (m_EffectType == EffectType.AddSpeed)
        {
            float currentSpeed = ship.Speed;

            ship.ChangeSpeed((int)m_Value);
            ship.AddTemporaryPowerup(10, () =>
            {
                ship.ChangeSpeed(currentSpeed);
            });
        }
        
        if (m_EffectType == EffectType.SetInvulnerability)
        {
            ship.SetIndestructible(true);
            ship.AddTemporaryPowerup((int)m_Value, () =>
            {
                ship.SetIndestructible(false);
            });
        }
    }
}