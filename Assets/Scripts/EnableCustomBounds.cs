using UnityEngine;

[ExecuteAlways]
public class EnableCustomBounds : MonoBehaviour
{
    public ParticleSystem targetParticleSystem;

    void OnEnable()
    {
        if (targetParticleSystem == null)
            targetParticleSystem = GetComponent<ParticleSystem>();

        // Force bounds size
        var renderer = targetParticleSystem.GetComponent<Renderer>();
        renderer.bounds = new Bounds(Vector3.zero, new Vector3(1000f, 500f, 1000f));

        Debug.Log("✅ Custom Bounds set manually.");
    }
}