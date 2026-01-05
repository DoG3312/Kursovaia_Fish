using UnityEngine;
using UnityEngine.SceneManagement;

public class f11 : MonoBehaviour
{
    private FullScreenMode currentMode;

    public static f11 Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        currentMode = Screen.fullScreenMode; // Инициализируем при старте
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            ToggleFullscreen();
        }
    }

    void ToggleFullscreen()
    {
        if (currentMode == FullScreenMode.FullScreenWindow)
        {
            currentMode = FullScreenMode.Windowed;
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
        else
        {
            currentMode = FullScreenMode.FullScreenWindow;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }
}
