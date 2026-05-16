using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager Instance { get; private set; }

    public static bool IsFireTV
    {
        get
        {
#if AMAZON_FIRE_TV
            return true;
#else
            return false;
#endif
        }
    }

    public static bool IsGamepadConnected { get; private set; }

    public static bool UseGamepadNavigation => IsFireTV || IsGamepadConnected;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        string[] joysticks = Input.GetJoystickNames();
        bool anyConnected = false;
        foreach (string name in joysticks)
        {
            if (!string.IsNullOrEmpty(name))
            {
                anyConnected = true;
                break;
            }
        }
        IsGamepadConnected = anyConnected;
    }
}
