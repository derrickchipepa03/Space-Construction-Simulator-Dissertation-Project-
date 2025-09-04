using UnityEngine;
using System.Collections;

public class PlayerHand : MonoBehaviour
{
    public static PlayerHand Instance;

    [Header("Hand Setup")]
    public Transform handTransform;
    private GameObject heldItem;
    private Vector3 originalPosition;

    [Header("Swing Settings")]
    public float swingDownAmount = 0.1f;
    public float swingForwardAmount = 0.1f;
    public float swingSpeed = 12f;

    [Header("Bobbing Settings")]
    public float bobbingSpeed = 6f;
    public float bobbingAmount = 0.08f;
    public float swayAmount = 0.05f;
    public float returnSpeed = 6f;

    private float bobbingTimer = 0;
    private bool isMoving = false;
    private bool isSwinging = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        originalPosition = handTransform.localPosition;
    }

    private void Update()
    {
        HandleMovementBobbing();

        if (Input.GetMouseButtonDown(0) && !isSwinging)
        {
            StartCoroutine(SwingAnimation());
        }
    }

    private void HandleMovementBobbing()
    {
        float moveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal")) + Mathf.Abs(Input.GetAxisRaw("Vertical"));
        isMoving = moveInput > 0;

        if (isSwinging) return;

        if (isMoving)
        {
            bobbingTimer += Time.deltaTime * bobbingSpeed;
            float vertical = Mathf.Sin(bobbingTimer) * bobbingAmount;
            float sway = Mathf.Cos(bobbingTimer / 2) * swayAmount;

            handTransform.localPosition = originalPosition + new Vector3(sway, vertical, 0);
        }
        else
        {
            handTransform.localPosition = Vector3.Lerp(handTransform.localPosition, originalPosition, Time.deltaTime * returnSpeed);
            bobbingTimer = 0;
        }
    }

    public void UpdateHeldItem(InventoryItem item)
    {
        if (heldItem != null)
            Destroy(heldItem);

        if (item != null && item.itemPrefab != null)
        {
            heldItem = Instantiate(item.itemPrefab, handTransform);
            heldItem.transform.localPosition = Vector3.zero;
            heldItem.transform.localRotation = Quaternion.identity;
            heldItem.transform.localScale = Vector3.one;
        }
    }

    public void TriggerHandMovement()
    {
        if (!isSwinging)
            StartCoroutine(SwingAnimation());
    }

    private IEnumerator SwingAnimation()
    {
        isSwinging = true;

        Vector3 swingTarget = originalPosition + new Vector3(0, -swingDownAmount, swingForwardAmount);
        float progress = 0f;

        // Swing down
        while (progress < 1f)
        {
            progress += Time.deltaTime * swingSpeed;
            handTransform.localPosition = Vector3.Lerp(originalPosition, swingTarget, progress);
            yield return null;
        }

        // Swing back
        progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * swingSpeed;
            handTransform.localPosition = Vector3.Lerp(swingTarget, originalPosition, progress);
            yield return null;
        }

        isSwinging = false;
    }
}