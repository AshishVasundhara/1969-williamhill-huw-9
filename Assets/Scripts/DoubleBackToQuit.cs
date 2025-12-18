using UnityEngine;

public sealed class DoubleBackToQuit : MonoBehaviour
{
    private static DoubleBackToQuit _instance;

    [Header("Settings")]
    [SerializeField] private float quitDelay = 2f;

    private float _lastBackPressedTime;

    private void Awake()
    {
        HandleSingleton();
    }

    private void Update()
    {
#if UNITY_ANDROID
        HandleAndroidBack();
#endif
    }

    private void HandleSingleton()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void HandleAndroidBack()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (Time.time - _lastBackPressedTime < quitDelay)
        {
            QuitApplication();
        }
        else
        {
            _lastBackPressedTime = Time.time;
            OnFirstBackPressed();
        }
    }

    private void OnFirstBackPressed()
    {
        // Hook UI Toast / Snackbar here if needed
        Debug.Log("Press back again to exit");
    }

    private void QuitApplication()
    {
        Application.Quit();
    }
}
