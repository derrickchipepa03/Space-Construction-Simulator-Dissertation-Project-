using UnityEngine;

public class FloatingBlueprint : MonoBehaviour
{
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;
    public float rotationSpeed = 30f;

    private Vector3 startPos;
    private bool isFrozen = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isFrozen) return;

        // Floating up and down
        Vector3 floatOffset = Vector3.up * Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPos + floatOffset;

        // Rotation
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    public void FreezeMotion()
    {
        isFrozen = true;
    }
}