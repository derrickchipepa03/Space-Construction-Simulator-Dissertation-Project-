using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HotbarManager : MonoBehaviour
{
    public GameObject hotbarSlotPrefab;
    public Transform hotbarGrid;
    private InventorySlot[] hotbarSlots;
    private int selectedHotbarIndex = 0;

    [Header("Player Hand System")]
    public Transform playerHand;
    private GameObject currentHeldItem;

    [Header("Placement Settings")]
    public LayerMask placementLayerMask;
    public float placementRange = 5f;

    [Header("Blueprint Validation")]
    public Color correctColor = Color.green;
    public Color incorrectColor = Color.red;
    public float flashDuration = 0.2f;

    [Header("Floating Settings")]
    public float wrongPlacementForce = 4f;

    [Header("After Placement Settings")]
    public Color placedColor = new Color(0.6f, 0.4f, 0.2f);

    private void Start()
    {
        InitializeHotbar();
        UpdateHotbarSelection();
    }

    private void Update()
    {
        HandleHotbarSwitching();
        HandleItemPlacement();
    }

    private void InitializeHotbar()
    {
        hotbarSlots = new InventorySlot[9];
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            GameObject newSlot = Instantiate(hotbarSlotPrefab, hotbarGrid);
            hotbarSlots[i] = newSlot.GetComponent<InventorySlot>();
        }
    }

    private void HandleHotbarSwitching()
    {
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectHotbarSlot(i);
                break;
            }
        }
    }

    private void SelectHotbarSlot(int index)
    {
        if (index < 0 || index >= hotbarSlots.Length) return;

        selectedHotbarIndex = index;
        UpdateHotbarSelection();
        EquipSelectedItem();
    }

    private void UpdateHotbarSelection()
    {
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            var slotImage = hotbarSlots[i].GetComponent<UnityEngine.UI.Image>();
            var outline = hotbarSlots[i].GetComponent<UnityEngine.UI.Outline>();

            if (i == selectedHotbarIndex)
            {
                outline.effectColor = Color.white;
                outline.effectDistance = new Vector2(3, 3);
                slotImage.rectTransform.localScale = new Vector3(1.2f, 1.2f, 1);
            }
            else
            {
                outline.effectColor = Color.gray;
                outline.effectDistance = new Vector2(1, 1);
                slotImage.rectTransform.localScale = Vector3.one;
            }
        }
    }

    private void EquipSelectedItem()
{
    if (currentHeldItem != null)
        Destroy(currentHeldItem);

    InventoryItem selectedItem = hotbarSlots[selectedHotbarIndex]?.GetItem();
    if (selectedItem != null && selectedItem.itemPrefab != null)
    {
        currentHeldItem = Instantiate(selectedItem.itemPrefab, playerHand);
        currentHeldItem.transform.localPosition = new Vector3(0.2f, -0.15f, 0.6f);
        currentHeldItem.transform.localRotation = Quaternion.Euler(0, 180, 0);
        currentHeldItem.transform.localScale = Vector3.one * 0.4f;

        // 🔔 Notify the tutorial that an item has been equipped
        FindObjectOfType<TutorialManager>()?.NotifyItemEquipped();
    }
}

    private void HandleItemPlacement()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        InventoryItem selectedItem = hotbarSlots[selectedHotbarIndex]?.GetItem();
        if (selectedItem == null || selectedItem.itemPrefab == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, placementRange, placementLayerMask))
        {
            BlueprintStructure blueprint = hit.collider.GetComponent<BlueprintStructure>();
            if (blueprint == null || blueprint.IsCompleted()) return;

            // ✅ Check if item matches the blueprint's required item
            if (blueprint.requiredItemName == selectedItem.itemName)
            {
                // ✅ We only visually show the item by parenting it to the blueprint
                GameObject placedVisual = Instantiate(selectedItem.itemPrefab, blueprint.transform);
                placedVisual.transform.localPosition = Vector3.zero;
                placedVisual.transform.localRotation = Quaternion.identity;
                placedVisual.transform.localScale = Vector3.one;

                // Remove any blueprint logic from the visual (to prevent it from being counted)
                BlueprintStructure bs = placedVisual.GetComponent<BlueprintStructure>();
                if (bs != null) Destroy(bs);

                // ✅ Apply "placed" material color
                Renderer[] renderers = placedVisual.GetComponentsInChildren<Renderer>();
                foreach (Renderer rend in renderers)
                {
                    Material newMat = new Material(Shader.Find("Standard"));
                    newMat.color = placedColor;
                    rend.material = newMat;
                }

                FindObjectOfType<TutorialManager>()?.NotifyItemPlaced();

                blueprint.MarkCompleted();
                blueprint.FlashColor(correctColor, flashDuration);
                StartCoroutine(SetBlueprintBrownAfterDelay(blueprint, flashDuration));
            }
            else
{
    blueprint.FlashColor(incorrectColor, flashDuration);

    if (SceneManager.GetActiveScene().name == "Level_03")
    {
        GameObject wrongObject = Instantiate(selectedItem.itemPrefab, blueprint.transform.position + Vector3.up * 0.5f, Quaternion.identity);
        Rigidbody rb = wrongObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.mass = 0.2f;
        rb.AddForce((Vector3.up * 1.5f + Random.insideUnitSphere) * wrongPlacementForce, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * 3f, ForceMode.Impulse);
        Destroy(wrongObject, 5f);

        // 🔥 Notify GameManager of a blueprint fail
        GameManager.Instance?.RegisterBlueprintFail();
    }
}
        }
    }

    private IEnumerator SetBlueprintBrownAfterDelay(BlueprintStructure blueprint, float delay)
    {
        yield return new WaitForSeconds(delay);
        blueprint.SetBlueprintColor(placedColor);
    }

    private void FixRigidbody(GameObject obj)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null) rb = obj.AddComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;

        FloatingBlueprint floating = obj.GetComponent<FloatingBlueprint>();
        if (floating != null) floating.enabled = true;
    }
}