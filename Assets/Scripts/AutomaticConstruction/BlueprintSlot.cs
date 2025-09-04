using UnityEngine;
using System.Collections;

public class BlueprintSlot : MonoBehaviour
{
    public string requiredTag = "Pickup";
    public bool isCompleted = false;

    [Header("Visual Feedback")]
    public Renderer targetRenderer;
    public Material normalMat;
    public Material flashMat;
    public float flashDuration = 0.4f;

    private void Start()
    {
        if (targetRenderer != null && normalMat != null)
        {
            targetRenderer.material = normalMat;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCompleted || !other.CompareTag(requiredTag)) return;

        Debug.Log("✅ Item placed in blueprint slot!");
        StartCoroutine(HandlePlacementVisual());

        isCompleted = true;

        if (LevelProgressionManager.Instance != null)
        {
            LevelProgressionManager.Instance.StructurePlaced();
        }
    }

    private IEnumerator HandlePlacementVisual()
    {
        if (targetRenderer != null && flashMat != null)
        {
            targetRenderer.material = flashMat;
        }

        yield return new WaitForSeconds(flashDuration);

        if (targetRenderer != null && normalMat != null)
        {
            targetRenderer.material = normalMat;
        }
    }

    public void FlashSuccess()
    {
        if (!isCompleted)
            StartCoroutine(HandlePlacementVisual());
    }

   public void MarkCompleted()
{
    isCompleted = true;

    if (targetRenderer != null && normalMat != null)
        targetRenderer.material = normalMat;

    Debug.Log($"🧩 {name} was marked COMPLETE!");

    if (LevelProgressionManager.Instance != null)
        LevelProgressionManager.Instance.StructurePlaced();

    if (GameManager.Instance != null)
        GameManager.Instance.CheckCompletion();
    else
        Debug.LogWarning("⚠ GameManager.Instance is NULL in BlueprintSlot!");
}
    }
