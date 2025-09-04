using UnityEngine;

public class LowGravityZone : MonoBehaviour
{
    public float lowGravity = -1f;
    private Vector3 originalGravity;

    private void Start()
    {
        originalGravity = Physics.gravity;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Physics.gravity = new Vector3(0, lowGravity, 0);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Physics.gravity = originalGravity;
        }
    }
}