using UnityEngine;
using UnityEngine.EventSystems;

public class StructurePlacer : MonoBehaviour
{
    public LayerMask placementLayer;
    public GameObject previewPrefab;
    private GameObject previewInstance;
    private InventoryItem currentSelectedItem;
    private bool isPlacing = false;

    void Update()
    {
        if (isPlacing)
            HandlePlacement();

        if (Input.GetMouseButtonDown(1) && isPlacing)
            CancelPlacement();
    }

    public void StartPlacement(InventoryItem selectedItem)
    {
        if (selectedItem == null || selectedItem.itemPrefab == null) return;

        currentSelectedItem = selectedItem;
        isPlacing = true;

        if (previewInstance != null)
            Destroy(previewInstance);

        previewInstance = Instantiate(selectedItem.itemPrefab);
        previewInstance.GetComponent<Collider>().enabled = false;
        previewInstance.layer = LayerMask.NameToLayer("Ignore Raycast");
    }

    private void HandlePlacement()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, placementLayer))
        {
            previewInstance.transform.position = hit.point;
            previewInstance.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                PlaceStructure(hit.point);
            }
        }
    }

    private void PlaceStructure(Vector3 position)
    {
        if (currentSelectedItem == null || currentSelectedItem.itemPrefab == null) return;

        GameObject placedObject = Instantiate(currentSelectedItem.itemPrefab, position, previewInstance.transform.rotation);
        placedObject.GetComponent<Collider>().enabled = true;

        // 🧩 Check for BlueprintStructure
        BlueprintStructure structure = placedObject.GetComponent<BlueprintStructure>();
        if (structure != null)
        {
            structure.MarkCompleted();
            Debug.Log($"🧩 BlueprintStructure placed and marked complete: {placedObject.name}");
        }

        // 🧩 Check for BlueprintSlot
        BlueprintSlot slot = placedObject.GetComponent<BlueprintSlot>();
        if (slot != null)
        {
            slot.MarkCompleted();
            Debug.Log($"🧩 BlueprintSlot placed and marked complete: {placedObject.name}");
        }

        // 🔄 Notify LevelProgressionManager
        if (LevelProgressionManager.Instance != null)
        {
            LevelProgressionManager.Instance.StructurePlaced();
        }

        // 🔁 Also trigger GameManager CheckCompletion() to update the UI and win condition
        if (GameManager.Instance != null)
        {
            Debug.Log("📈 Calling GameManager.CheckCompletion() after manual placement");
            GameManager.Instance.CheckCompletion();
        }
        else
        {
            Debug.LogWarning("⚠ GameManager.Instance is null. Check if it's assigned in the scene.");
        }

        Debug.Log($"✅ Placed {currentSelectedItem.itemName} at {position}");

        CancelPlacement();
    }

    private void CancelPlacement()
    {
        isPlacing = false;
        currentSelectedItem = null;

        if (previewInstance != null)
            Destroy(previewInstance);

        Debug.Log("❌ Placement canceled.");
    }
}