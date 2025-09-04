using UnityEngine;

public class ConveyorMover : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public Vector3 moveDirection = Vector3.back; // ✅ Default direction (-Z)
    private bool isMoving = true;

    void Update()
    {
        if (isMoving)
        {
            transform.Translate(moveDirection.normalized * moveSpeed * Time.deltaTime);
        }
    }

    public void StopMoving()
    {
        isMoving = false;
    }

    public void ResumeMoving()
    {
        isMoving = true;
    }
}