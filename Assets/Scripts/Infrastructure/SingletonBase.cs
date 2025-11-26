using UnityEngine;

public abstract class SingletonBase<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }

    [Header("Singleton")]
    [SerializeField] private bool m_DontDestroyOnLoad = false;

    public void Init()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this as T;

        if (m_DontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}