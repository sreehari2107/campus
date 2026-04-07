using UnityEngine;

public class CameraArrowTest : MonoBehaviour
{
    public GameObject arrowPrefab;
    private GameObject spawnedArrow;

    void Start()
    {
        // Spawn arrow after 3 seconds
        Invoke("SpawnArrow", 3f);
    }

    void SpawnArrow()
    {
        if (spawnedArrow != null) Destroy(spawnedArrow);

        // Create a simple colored cube - no shader needed
        spawnedArrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
        
        // Make it bright red - guaranteed visible
        var renderer = spawnedArrow.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        renderer.material.color = Color.red;
        
        // Scale it big
        spawnedArrow.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        
        // Make it child of camera so it always stays in view
        Transform cam = Camera.main.transform;
        spawnedArrow.transform.SetParent(cam);
        
        // Position: 1.5m in front of camera, slightly down
        spawnedArrow.transform.localPosition = new Vector3(0, -0.2f, 1.5f);
        spawnedArrow.transform.localRotation = Quaternion.identity;
        
        Debug.Log("[TEST] Red cube spawned in front of camera!");
    }
}