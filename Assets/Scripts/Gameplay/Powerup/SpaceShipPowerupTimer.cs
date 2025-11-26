using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SpaceShipPowerupTimer : MonoBehaviour
{
    public int Duration = 30;

    public UnityAction BackAction;

    private void Start()
    {
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        while (Duration > 0)
        {
            yield return new WaitForSeconds(1);
            Duration--;
        }

        BackAction?.Invoke();
        Destroy(this);
    }
}