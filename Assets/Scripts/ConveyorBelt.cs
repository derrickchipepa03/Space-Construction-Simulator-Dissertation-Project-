using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    public float speed = 2.0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.linearVelocity = transform.forward * speed;
        }
    }
}