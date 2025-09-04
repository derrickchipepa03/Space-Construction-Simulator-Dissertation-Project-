using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RoboticArm : MonoBehaviour
{
    [Header("Arm Joints")]
    public Transform shoulder;
    public Transform elbow;
    public Transform gripper;
    public Transform itemHolder;

    [Header("Sequence Points (Normal Mode)")]
    public List<Transform> pickupPoints;
    public List<Transform> dropOffPoints;
    public List<GameObject> itemPrefabs;

    [Header("Settings")]
    public float rotationSpeed = 80f;
    public float gripperOffsetY = 0.1f;
    public float delayBetweenPlacements = 0.5f;

    [Header("Appearance Settings")]
    public Color brownColor = new Color(0.6f, 0.4f, 0.2f);

    [Header("Satellite Construction Settings (NEW)")]
    public bool satelliteMode = false;
    public List<GameObject> satellitePrefabs;
    public List<Transform> satelliteDropPoints;
    public Transform spawnBenchPoint;

    private int currentIndex = 0;
    private GameObject heldItem;
    private GameObject itemToPickUp;
    private Vector3 heldItemOriginalScale;

    private bool isBusy = false;
    private bool sequenceStarted = false;
    private bool isSpawning = false;

    private enum ArmState { Idle, Grabbing, ToDrop, Dropping }
    private ArmState state = ArmState.Idle;

    private void Update()
    {
        if (!isBusy) return;

        if (state == ArmState.ToDrop)
        {
            Vector3 targetPos = satelliteMode ? satelliteDropPoints[currentIndex].position : dropOffPoints[currentIndex].position;
            RotateArm(targetPos);

            if (IsArmAligned(targetPos))
            {
                StartCoroutine(DropItem());
            }
        }

        if (heldItem != null)
        {
            heldItem.transform.localScale = heldItemOriginalScale;
        }
    }

    public void StartSequence()
    {
        if (!sequenceStarted)
        {
            sequenceStarted = true;
            StartCoroutine(SpawnNextItem());
        }
    }

    public void StartSatelliteConstruction()
    {
        if (!sequenceStarted)
        {
            sequenceStarted = true;
            currentIndex = 0;
            satelliteMode = true;
            StartCoroutine(SpawnNextItem());
        }
    }

    private IEnumerator SpawnNextItem()
{
    if (isSpawning)
    {
        Debug.LogWarning("⚠️ Spawn already in progress, skipping...");
        yield break;
    }

    isSpawning = true;

    if (satelliteMode)
    {
        if (currentIndex >= satellitePrefabs.Count)
        {
            Debug.Log("✅ Satellite complete!");
            isSpawning = false;
            yield break;
        }

        itemToPickUp = Instantiate(satellitePrefabs[currentIndex], spawnBenchPoint.position, Quaternion.identity);

        if (itemToPickUp.TryGetComponent<BlueprintStructure>(out var blueprint))
            Destroy(blueprint);
    }
    else
    {
        if (currentIndex >= pickupPoints.Count)
        {
            Debug.Log("✅ Normal sequence complete!");
            isSpawning = false;
            yield break;
        }

        itemToPickUp = Instantiate(itemPrefabs[currentIndex], pickupPoints[currentIndex].position, Quaternion.identity);

        if (itemToPickUp.TryGetComponent<BlueprintStructure>(out var blueprint))
            Destroy(blueprint);
    }

    if (itemToPickUp != null)
    {
        itemToPickUp.tag = "Pickup";

        if (!itemToPickUp.TryGetComponent<Rigidbody>(out var rb))
            rb = itemToPickUp.AddComponent<Rigidbody>();

        rb.isKinematic = false;

        if (!itemToPickUp.TryGetComponent<Collider>(out _))
            itemToPickUp.AddComponent<BoxCollider>();
    }

    yield return new WaitForSeconds(0.5f);
    StartPickup();

    isSpawning = false;
}
    public void AssignItem(GameObject item)
    {
        if (!isBusy && heldItem == null)
        {
            itemToPickUp = item;
            StartPickup();
        }
    }

    public void StartPickup()
    {
        if (!isBusy && itemToPickUp != null)
        {
            isBusy = true;
            StartCoroutine(GrabItem());
        }
    }

    private IEnumerator GrabItem()
    {
        state = ArmState.Grabbing;

        Vector3 original = gripper.position;
        Vector3 down = satelliteMode
            ? new Vector3(original.x, spawnBenchPoint.position.y + gripperOffsetY, original.z)
            : new Vector3(original.x, pickupPoints[currentIndex].position.y + gripperOffsetY, original.z);

        yield return MoveGripper(original, down);

        heldItem = itemToPickUp;

        if (heldItem != null)
        {
            if (heldItem.TryGetComponent<Rigidbody>(out var rb))
                rb.isKinematic = true;

            heldItemOriginalScale = heldItem.transform.localScale;

            heldItem.transform.SetParent(itemHolder, true);
            heldItem.transform.localPosition = Vector3.zero;
            heldItem.transform.localRotation = Quaternion.identity;
            heldItem.transform.localScale = heldItemOriginalScale;
        }

        yield return MoveGripper(down, original);
        state = ArmState.ToDrop;
    }

    private IEnumerator DropItem()
    {
        state = ArmState.Dropping;

        Vector3 original = gripper.position;
        Vector3 down = satelliteMode
            ? new Vector3(original.x, satelliteDropPoints[currentIndex].position.y + gripperOffsetY, original.z)
            : new Vector3(original.x, dropOffPoints[currentIndex].position.y + gripperOffsetY, original.z);

        yield return MoveGripper(original, down);

       if (heldItem != null)
{
    Transform targetDrop = satelliteMode ? satelliteDropPoints[currentIndex] : dropOffPoints[currentIndex];

    heldItem.transform.SetParent(null);
    heldItem.transform.position = targetDrop.position;

    // ✅ Cylinder-specific rotation fix
    if (heldItem.name.ToLower().Contains("cylinder"))
    {
        heldItem.transform.rotation = targetDrop.rotation * Quaternion.Euler(90f, 0f, 0f);
    }
    else
    {
        heldItem.transform.rotation = targetDrop.rotation;
    }

    heldItem.transform.localScale = heldItemOriginalScale;

    // Blueprint coloring and finalizing (unchanged)
    if (targetDrop.TryGetComponent<BlueprintStructure>(out var blueprint))
    {
        blueprint.SetBlueprintColor(Color.green);
        blueprint.MarkCompleted();
        StartCoroutine(SetBlueprintToBrownAfterDelay(blueprint, 0.3f));

        Renderer[] renderers = heldItem.GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
        {
            foreach (var mat in rend.materials)
            {
                mat.color = brownColor;
            }
        }
    }
}

        yield return MoveGripper(down, original);

        heldItem = null;
        itemToPickUp = null;
        isBusy = false;
        state = ArmState.Idle;

        currentIndex++;
        yield return new WaitForSeconds(delayBetweenPlacements);

        StartCoroutine(SpawnNextItem());
    }

    private IEnumerator MoveGripper(Vector3 from, Vector3 to)
    {
        float duration = 0.4f;
        float t = 0f;

        while (t < 1f)
        {
            gripper.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
            t += Time.deltaTime / duration;
            yield return null;
        }

        gripper.position = to;
    }

    private void RotateArm(Vector3 target)
    {
        Vector3 shoulderDir = new Vector3(target.x, shoulder.position.y, target.z) - shoulder.position;
        Quaternion shoulderRot = Quaternion.LookRotation(shoulderDir);
        shoulder.rotation = Quaternion.RotateTowards(shoulder.rotation, shoulderRot, rotationSpeed * Time.deltaTime);

        Vector3 elbowDir = target - elbow.position;
        Quaternion elbowRot = Quaternion.LookRotation(elbowDir);
        elbow.rotation = Quaternion.RotateTowards(elbow.rotation, elbowRot, rotationSpeed * Time.deltaTime);
    }

    private bool IsArmAligned(Vector3 target)
    {
        Vector3 flatTarget = new Vector3(target.x, shoulder.position.y, target.z);
        float shoulderAngle = Quaternion.Angle(shoulder.rotation, Quaternion.LookRotation(flatTarget - shoulder.position));
        float elbowAngle = Quaternion.Angle(elbow.rotation, Quaternion.LookRotation(target - elbow.position));
        return shoulderAngle < 5f && elbowAngle < 5f;
    }

    private IEnumerator SetBlueprintToBrownAfterDelay(BlueprintStructure blueprint, float delay)
    {
        yield return new WaitForSeconds(delay);
        blueprint.SetBlueprintColor(brownColor);
    }

    public bool IsBusy() => isBusy;
}