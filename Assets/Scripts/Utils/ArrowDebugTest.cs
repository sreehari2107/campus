// Create new script: Assets/Scripts/Utils/ArrowDebugTest.cs
using UnityEngine;

public class ArrowDebugTest : MonoBehaviour
{
    public GameObject arrowPrefab;
    private GameObject testArrow;

    void Update()
    {
        // Press T on keyboard OR tap screen to spawn test arrow
        if (Input.GetKeyDown(KeyCode.T) || 
            (Input.touchCount > 0 && 
             Input.GetTouch(0).phase == TouchPhase.Began))
        {
            SpawnTestArrow();
        }
    }

    void SpawnTestArrow()
    {
        if (testArrow != null) Destroy(testArrow);

        Transform cam = Camera.main?.transform;
        if (cam == null) { Debug.LogError("No camera!"); return; }

        // Spawn 2m directly in front of camera
        Vector3 pos = cam.position + cam.forward * 2f;
        
        testArrow = Instantiate(arrowPrefab, pos, cam.rotation);
        testArrow.transform.localScale = Vector3.one * 2f;

        Debug.Log($"[TEST] Arrow at {pos} camera at {cam.position}");
    }
}