using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float gravityForce = 10f;
    public float jumpForce = 8f;
    public float slopeFriction = 0.5f; // For rocky terrain sliding
    public float surfaceDrag = 1f;

    [Header("Planet Gravity")]
    public Transform planetCenter;

    private Rigidbody rb;
    private bool isGrounded;
    private bool canMove = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    private void FixedUpdate()
    {
        ApplyCustomGravity();

        if (canMove)
        {
            MovePlayer();
        }

        ApplySurfaceDrag();
    }

    private void Update()
    {
        if (canMove && isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    private void ApplyCustomGravity()
    {
        Vector3 gravityDirection = (planetCenter.position - transform.position).normalized;
        rb.AddForce(gravityDirection * gravityForce, ForceMode.Acceleration);

        // Rotate the player upright based on gravity pull
        Quaternion targetRotation = Quaternion.FromToRotation(transform.up, -gravityDirection) * transform.rotation;
        rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, 10f * Time.fixedDeltaTime);
    }

    private void MovePlayer()
    {
        float inputX = Input.GetAxis("Horizontal");
        float inputZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = (transform.forward * inputZ + transform.right * inputX).normalized;
        Vector3 movement = moveDirection * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + movement);
    }

    private void ApplySurfaceDrag()
    {
        if (isGrounded)
        {
            rb.linearDamping = surfaceDrag;
        }
        else
        {
            rb.linearDamping = 0f;
        }
    }

    private void Jump()
    {
        Vector3 jumpDirection = transform.up;
        rb.AddForce(jumpDirection * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    // Improved ground detection for terrain and rocky surfaces
    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            // Check if contact is beneath the player
            if (Vector3.Dot(contact.normal, transform.up) > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }

        isGrounded = false;
    }

    private void OnCollisionExit(Collision collision)
    {
        isGrounded = false;
    }

    // External control (e.g., pause game, disable controls)
    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;
        if (!enabled) rb.linearVelocity = Vector3.zero;
    }
}