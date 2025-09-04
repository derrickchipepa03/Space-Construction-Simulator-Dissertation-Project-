using UnityEngine;

public class AIDroneFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 2, -2);
    public float followSpeed = 3f;
    public float floatAmplitude = 0.3f;
    public float floatFrequency = 1f;

    private Vector3 initialOffset;

    void Start()
    {
        initialOffset = offset;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 floatOffset = new Vector3(0, Mathf.Sin(Time.time * floatFrequency) * floatAmplitude, 0);
        Vector3 targetPos = player.position + initialOffset + floatOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        transform.LookAt(player.position); // Optional: face the player
    }
}