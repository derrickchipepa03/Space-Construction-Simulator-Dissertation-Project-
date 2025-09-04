using UnityEngine;
using System.Collections;

public class PlayerHandMovement : MonoBehaviour
{
    [Header("Hand Settings")]
    public Transform handTransform;

    [Header("Bobbing & Sway")]
    public float bobbingSpeed = 6f;
    public float bobbingAmount = 0.08f;
    public float swayAmount = 0.05f;
    public float returnSpeed = 6f;

    [Header("Swing Settings")]
    [Range(0.05f, 0.3f)]
    public float swingRadius = 0.12f;

    [Range(0.1f, 0.5f)]
    public float swingDuration = 0.25f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private float bobbingTimer = 0f;
    private bool isMoving = false;
    private bool isSwinging = false;

    private void Start()
    {
        if (handTransform == null)
        {
            Debug.LogError("❌ Hand Transform is not assigned! Assign it in the Inspector.");
            return;
        }

        originalPosition = handTransform.localPosition;
        originalRotation = handTransform.localRotation;
    }

    private void Update()
    {
        HandleBobbing();

        // ✅ Don't swing if UI is open
        if (Input.GetMouseButtonDown(0) && !isSwinging && !UIStateManager.Instance.isUIOpen)
        {
            StartCoroutine(SwingAnimation());
        }
    }

    private void HandleBobbing()
    {
        float moveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal")) + Mathf.Abs(Input.GetAxisRaw("Vertical"));
        isMoving = moveInput > 0;

        if (isSwinging) return;

        if (isMoving)
        {
            bobbingTimer += Time.deltaTime * bobbingSpeed;
            float verticalBobbing = Mathf.Sin(bobbingTimer) * bobbingAmount;
            float sideSway = Mathf.Cos(bobbingTimer / 2) * swayAmount;

            handTransform.localPosition = originalPosition + new Vector3(sideSway, verticalBobbing, 0);
        }
        else
        {
            handTransform.localPosition = Vector3.Lerp(handTransform.localPosition, originalPosition, Time.deltaTime * returnSpeed);
            bobbingTimer = 0;
        }
    }

    private IEnumerator SwingAnimation()
    {
        isSwinging = true;

        Vector3 center = originalPosition + new Vector3(-swingRadius, -swingRadius, 0.1f); // center of circular motion
        float angle = 0f;

        while (angle < 360f)
        {
            angle += (Time.deltaTime / swingDuration) * 360f;
            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(rad) * swingRadius;
            float y = Mathf.Sin(rad) * swingRadius;

            handTransform.localPosition = center + new Vector3(x, y, 0);
            yield return null;
        }

        handTransform.localPosition = originalPosition;
        isSwinging = false;
    }
}