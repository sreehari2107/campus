using UnityEngine;
using UnityEngine.SceneManagement;

// ============================================================
// AppStateManager — Tracks global app state between scenes
// Part of: CampusAR Navigator
// ============================================================
public class AppStateManager : MonoBehaviour
{
    public static AppStateManager Instance { get; private set; }

    public enum AppState { MainMenu, MapView, ARNavigation }
    public AppState currentState { get; private set; }

    public string selectedRoomId { get; private set; }
    public int selectedFloor { get; private set; } = 1;

    private const string FIRST_LAUNCH_KEY = "IsFirstLaunch";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;

            if (IsFirstLaunch())
            {
                selectedFloor = 1;
                selectedRoomId = null;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu") currentState = AppState.MainMenu;
        else if (scene.name == "MapView") currentState = AppState.MapView;
        else if (scene.name == "ARNavigation") currentState = AppState.ARNavigation;
        
        Debug.Log($"[AppStateManager] State changed to {currentState}");
    }

    /// <summary>
    /// Persists the selected room ID across scenes.
    /// </summary>
    public void SetSelectedRoom(string roomId)
    {
        selectedRoomId = roomId;
    }

    /// <summary>
    /// Persists the selected floor across scenes.
    /// </summary>
    public void SetSelectedFloor(int floor)
    {
        selectedFloor = floor;
    }

    /// <summary>
    /// Checks if the app is being launched for the very first time.
    /// </summary>
    public bool IsFirstLaunch()
    {
        return PlayerPrefs.GetInt(FIRST_LAUNCH_KEY, 1) == 1;
    }

    /// <summary>
    /// Marks the first launch tag as complete.
    /// </summary>
    public void MarkLaunched()
    {
        PlayerPrefs.SetInt(FIRST_LAUNCH_KEY, 0);
        PlayerPrefs.Save();
    }
}
