using UnityEngine;
using System.Collections;

public class BlueprintStructure : MonoBehaviour
{
    public string requiredItemName;
    public bool isSceneBlueprint = true;

    private Renderer objectRenderer;
    private Color originalColor;
    private bool isPlaced = false;

    [Header("Effect Settings")]
    public Color flashColor = Color.cyan;
    public int flashCount = 3;
    public float flashDuration = 0.1f;
    public float bobDuration = 0.5f;
    public float bobHeight = 0.3f;
    public Color placedColor = new Color(0.6f, 0.4f, 0.2f);

    private void Awake()
    {
        if (!gameObject.scene.IsValid())
        {
            isSceneBlueprint = false;
            this.enabled = false;
            return;
        }

        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
            originalColor = objectRenderer.material.color;
    }

    public void FlashColor(Color flashColor, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FlashColorCoroutine(flashColor, duration));
    }

    private IEnumerator FlashColorCoroutine(Color flashColor, float duration)
    {
        if (objectRenderer != null)
        {
            objectRenderer.material.color = flashColor;
            yield return new WaitForSeconds(duration);
            objectRenderer.material.color = originalColor;
        }
    }

    public void SetBlueprintColor(Color color)
    {
        if (objectRenderer != null)
            objectRenderer.material.color = color;
    }

    public void UpdateOriginalColor(Color newColor)
    {
        originalColor = newColor;
    }

    public Renderer GetRenderer()
    {
        return objectRenderer;
    }

    public Color GetOriginalColor()
    {
        return originalColor;
    }

    public void MarkCompleted()
    {
        if (isPlaced) return;

        isPlaced = true;
        Debug.Log($"✅ Blueprint marked complete: {name}");

        FloatingBlueprint floating = GetComponent<FloatingBlueprint>();
        if (floating != null)
            floating.FreezeMotion();

        if (isSceneBlueprint && GameManager.Instance != null)
        {
            GameManager.Instance.CheckCompletion();
        }
    }

    public bool IsCompleted()
    {
        return isPlaced;
    }

    public IEnumerator ActivateEffect()
    {
        yield return StartCoroutine(ActivateWholeStructure());
    }

    private IEnumerator ActivateWholeStructure()
    {
        Debug.Log("🚀 ActivateWholeStructure called");

        Transform parent = transform.parent;
        if (parent == null)
        {
            Debug.LogWarning("❌ No parent transform found for blueprint");
            yield break;
        }

        BlueprintStructure[] parts = parent.GetComponentsInChildren<BlueprintStructure>();
        if (parts.Length == 0)
        {
            Debug.LogWarning("❌ No BlueprintStructure parts found under parent!");
            yield break;
        }

        // Only allow the first (alphabetically/top) to trigger animation
        if (parts[0] != this) yield break;

        Debug.Log($"🧩 Found {parts.Length} blueprint parts under parent: {parent.name}");

        Vector3[] start = new Vector3[parts.Length];
        Vector3[] mid = new Vector3[parts.Length];
        Vector3[] end = new Vector3[parts.Length];

        float riseDuration = 0.6f;

        for (int i = 0; i < parts.Length; i++)
        {
            start[i] = parts[i].transform.position;
            mid[i] = start[i] + Vector3.up * 2f;
            end[i] = mid[i] + Vector3.up * bobHeight;
        }

        // Initial flash white
        foreach (var p in parts)
            if (p.objectRenderer != null)
                p.objectRenderer.material.color = Color.white;
        yield return new WaitForSeconds(0.15f);

        foreach (var p in parts)
            if (p.objectRenderer != null)
                p.objectRenderer.material.color = p.originalColor;
        yield return new WaitForSeconds(0.1f);

        // Rise
        float elapsed = 0f;
        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / riseDuration);
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].transform.position = Vector3.Lerp(start[i], mid[i], t);
            }
            yield return null;
        }

        // Bob
        elapsed = 0f;
        while (elapsed < bobDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Sin((elapsed / bobDuration) * Mathf.PI);
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].transform.position = Vector3.Lerp(mid[i], end[i], t);
            }
            yield return null;
        }

        // Flash
        for (int f = 0; f < flashCount; f++)
        {
            foreach (var p in parts)
                if (p.objectRenderer != null)
                    p.objectRenderer.material.color = Color.white;
            yield return new WaitForSeconds(flashDuration);

            foreach (var p in parts)
                if (p.objectRenderer != null)
                    p.objectRenderer.material.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
        }

        // Final color and update
        foreach (var p in parts)
        {
            if (p.objectRenderer != null)
            {
                p.objectRenderer.material.color = placedColor;
                p.UpdateOriginalColor(placedColor);
            }
        }

        Debug.Log("✅ Blueprint group animation complete");
    }
}