using UnityEngine;

public class FlashOnPlace : MonoBehaviour
{
    public Renderer targetRenderer;
    public Material flashMat;
    public Material originalMat;
    public float flashDuration = 0.4f;

    public void Flash()
    {
        if (targetRenderer == null || flashMat == null || originalMat == null)
        {
            Debug.LogWarning("❗ FlashOnPlace missing references.");
            return;
        }

        StartCoroutine(FlashRoutine());
    }

    private System.Collections.IEnumerator FlashRoutine()
    {
        targetRenderer.material = flashMat;
        yield return new WaitForSeconds(flashDuration);
        targetRenderer.material = originalMat;
    }
}