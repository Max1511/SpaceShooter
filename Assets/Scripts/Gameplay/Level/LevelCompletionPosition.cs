using UnityEngine;

public class LevelCompletionPosition : LevelCondition
{
    [SerializeField] private Finish m_Finish;

    public override bool IsCompleted
    {
        get
        {
            if (Player.Instance.ActiveShip == null) return false;

            if (m_Finish.IsOnFinish)
            {
                return true;
            }
            return false;
        }
    }
}