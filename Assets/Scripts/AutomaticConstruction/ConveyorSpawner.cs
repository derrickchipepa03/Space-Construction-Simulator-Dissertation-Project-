using UnityEngine;

public class ConveyorSpawner : MonoBehaviour
{
    [Header("Item Prefabs")]
    public GameObject[] itemPrefabs;
    public Transform spawnPoint;
    public Vector3 direction = Vector3.back;  // Default movement

    private int currentIndex = 0;

    public void SpawnItem()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0)
        {
            Debug.LogWarning("⚠ No item prefabs assigned!");
            return;
        }

        if (currentIndex >= itemPrefabs.Length)
        {
            Debug.Log("✅ All items spawned. No more items left.");
            return;
        }

        GameObject prefabToSpawn = itemPrefabs[currentIndex];
        GameObject item = Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);

        // Always remove BlueprintStructure if it exists (spawner shouldn't have blueprint behavior)
        if (item.TryGetComponent<BlueprintStructure>(out var blueprint))
        {
            Destroy(blueprint);
            Debug.Log($"🧹 Removed BlueprintStructure from {item.name}");
        }

        // Ensure Rigidbody for physics
        if (!item.TryGetComponent<Rigidbody>(out var rb))
            rb = item.AddComponent<Rigidbody>();

        rb.isKinematic = true; // Float on conveyor

        // Ensure ConveyorMover exists
        ConveyorMover mover = item.GetComponent<ConveyorMover>();
        if (mover == null)
            mover = item.AddComponent<ConveyorMover>();

        mover.moveDirection = direction;
        mover.enabled = true;

        item.tag = "Pickup"; // Mark as pickupable

        Debug.Log($"📦 Spawned and moving item: {item.name}");

        currentIndex++;
    }
}