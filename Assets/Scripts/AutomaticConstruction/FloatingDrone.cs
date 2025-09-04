using UnityEngine;

public class FloatingDrone : MonoBehaviour
{
    [Header("Float Settings")]
    public float floatSpeed = 1f;
    public float floatHeight = 0.3f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 40f;

    [Header("Orbit Settings")]
    public Transform orbitCenter;
    public float minOrbitRadius = 1.5f;
    public float maxOrbitRadius = 3.5f;
    public float minOrbitSpeed = 10f;
    public float maxOrbitSpeed = 30f;
    public bool enableOrbit = true;

    private float orbitRadius;
    private float orbitSpeed;
    private float orbitAngle;
    private float baseY;

    private void Start()
    {
        baseY = transform.position.y;

        // Set orbit center if not assigned
        if (orbitCenter == null)
        {
            orbitCenter = new GameObject("RandomOrbitCenter").transform;
            orbitCenter.position = transform.position;
        }

        // Randomize orbit properties
        orbitRadius = Random.Range(minOrbitRadius, maxOrbitRadius);
        orbitSpeed = Random.Range(minOrbitSpeed, maxOrbitSpeed);
        orbitAngle = Random.Range(0f, 360f);
    }

    private void Update()
    {
        // Floating motion
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        float currentY = baseY + yOffset;

        // Orbit motion
        if (enableOrbit && orbitCenter != null)
        {
            orbitAngle += orbitSpeed * Time.deltaTime;
            float rad = orbitAngle * Mathf.Deg2Rad;
            Vector3 orbitPos = new Vector3(
                orbitCenter.position.x + Mathf.Cos(rad) * orbitRadius,
                currentY,
                orbitCenter.position.z + Mathf.Sin(rad) * orbitRadius
            );

            transform.position = orbitPos;
        }
        else
        {
            transform.position = new Vector3(transform.position.x, currentY, transform.position.z);
        }

        // Drone self-rotation
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}