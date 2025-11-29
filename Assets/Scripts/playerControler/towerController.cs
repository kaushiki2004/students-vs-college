using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.XR;

public class towerController : MonoBehaviour
{
    [Header("Setup")]
    public Camera cam;                 // camera to convert mouse → world
    public GameObject towerPrefab;     // your tower prefab
    public float towerX = -7f;         // fixed X for all towers (left side)
    public float minY = -3f;           // allowed vertical range
    public float maxY = 3f;

    [Header("Towers Limit")]
    public int maxTowers = 4;          // total the player can place
    public TextMeshProUGUI towersText; // reference to UI text

    private int remainingTowers;

    public LayerMask towerLayer;  // add this at top with other fields

    bool IsSpotBlocked(Vector3 pos)
    {
        float radius = 0.5f; // adjust based on your tower size
        // Check if there's already a tower in this circle
        var hit = Physics2D.OverlapCircle(pos, radius, towerLayer);
        return hit != null;
    }
    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main;
        }
        remainingTowers = maxTowers;
        UpdateTowersUI();
    }

    void Update()
    {
        HandleTowerPlacement();
    }

    void HandleTowerPlacement()
    {
        // Only respond to left mouse button
        if (!Input.GetMouseButtonDown(0)) return;

        // No towers left? Ignore clicks
        if (remainingTowers <= 0) return;

        if (cam == null) return;

        // Convert mouse position (screen) → world position
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);

        // We only care about x, y; z should be 0 in 2D
        worldPos.z = 0f;

        // Clamp Y into allowed range
        float clampedY = Mathf.Clamp(worldPos.y, minY, maxY);

        // Force X to be constant on the left side
        Vector3 finalPos = new Vector3(towerX, clampedY, 0f);

        PlaceTowerAt(finalPos);
    }

    void PlaceTowerAt(Vector3 worldPos)
    {
        if (towerPrefab == null) return;

        // Optional: prevent overlapping towers
        if (IsSpotBlocked(worldPos))
        {
            Debug.Log("Cannot place tower here, spot is blocked.");
            return;
        }

        Instantiate(towerPrefab, worldPos, Quaternion.identity);

        remainingTowers--;
        UpdateTowersUI();
    }

    void UpdateTowersUI()
    {
        if (towersText != null)
        {
            towersText.text = "Towers Left: " + remainingTowers;
        }
    }
}
