using UnityEngine;

public class MaterialSpawner : MonoBehaviour
{
    public GameObject materialPrefab;
    public Transform spawnPoint;
    private GameObject currentMaterial;

    public GameObject SpawnMaterial()
    {
        if (currentMaterial == null)
        {
            currentMaterial = Instantiate(materialPrefab, spawnPoint.position, Quaternion.identity);
        }
        return currentMaterial;
    }

    public void ClearMaterial()
    {
        currentMaterial = null;
    }
}