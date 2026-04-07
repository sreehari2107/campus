using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

// ============================================================
// SceneLoader — Utility to load scenes with fade transitions
// Part of: CampusAR Navigator
// ============================================================
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeDuration = 0.3f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            if (fadeImage != null)
            {
                fadeImage.gameObject.SetActive(true);
                fadeImage.color = new Color(0, 0, 0, 0);
                fadeImage.raycastTarget = false;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Loads the scene instantly.
    /// </summary>
    public static void LoadScene(string sceneName)
    {
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SceneLoader] Failed to load scene {sceneName}: {e.Message}");
        }
    }

    /// <summary>
    /// Loads a scene with a fade-to-black transition.
    /// </summary>
    public static void LoadSceneWithTransition(string sceneName)
    {
        if (Instance != null)
        {
            Instance.StartCoroutine(Instance.TransitionRoutine(sceneName));
        }
        else
        {
            LoadScene(sceneName);
        }
    }

    private IEnumerator TransitionRoutine(string sceneName)
    {
        if (fadeImage == null)
        {
            LoadScene(sceneName);
            yield break;
        }

        // Fade out
        fadeImage.raycastTarget = true;
        float elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, elapsed / fadeDuration);
            yield return null;
        }
        fadeImage.color = Color.black;

        // Load scene
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SceneLoader] Failed to load scene {sceneName}: {e.Message}");
        }

        // Must wait one frame for scene activation
        yield return null;

        // Fade in
        elapsed = 0;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = new Color(0, 0, 0, 1f - (elapsed / fadeDuration));
            yield return null;
        }
        
        fadeImage.color = new Color(0, 0, 0, 0);
        fadeImage.raycastTarget = false;
    }
}
