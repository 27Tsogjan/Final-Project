/*  InventoryToggle.cs
    Controls the inventory menu and its item list.

    System is inspired by Final Fantasy VII Rebirth
*/

using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class InventoryToggle : MonoBehaviour
{
    [Header("Menu")]
    public Canvas inventoryCanvas;
    public KeyCode toggleKey = KeyCode.I;
    public bool startOpen = false;

    [Header("Item List")]
    [SerializeField] private Transform itemListParent;
    [SerializeField] private InventorySlot itemRowPrefab;

    [Header("Category Buttons")]
    [SerializeField] private Button itemsButton;
    [SerializeField] private Button equipmentButton;
    [SerializeField] private Button keyItemsButton;

    [Header("Category Header")]
    [SerializeField] private Text categoryHeaderText;

    [Header("Item Details")]
    [SerializeField] private Image detailsIcon;
    [SerializeField] private Text detailsName;
    [SerializeField] private Text detailsDescription;
    [SerializeField] private Text detailsQuantity;

    [Header("Item Actions")]
    [SerializeField] private Button useButton;
    [SerializeField] private Button equipButton;

    [Header("Gold")]
    [SerializeField] private Text goldText;

    private ItemCategory currentCategory = ItemCategory.Items;
    private InventoryItem selectedItem;

    private void Start() {
        if (inventoryCanvas != null) {
            inventoryCanvas.enabled = startOpen;
        }

        if (itemsButton != null) {
            itemsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Items); });
        }

        if (equipmentButton != null) {
            equipmentButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Equipment); });
        }

        if (keyItemsButton != null) {
            keyItemsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.KeyItems); });
        }

        if (useButton != null) {
            useButton.onClick.AddListener(UseSelectedItem);
        }

        if (equipButton != null) {
            equipButton.onClick.AddListener(EquipSelectedItem);
        }

        Debug.Log("InventoryToggle Start | items:" + (itemsButton != null) +
                " equipment:" + (equipmentButton != null) +
                " keys:" + (keyItemsButton != null) +
                " header:" + (categoryHeaderText != null) +
                " listParent:" + (itemListParent != null) +
                " rowPrefab:" + (itemRowPrefab != null), this);

        ShowCategory(ItemCategory.Items);
    }

    private void Update() {
        if (inventoryCanvas == null) {
            return;
        }

        if (Input.GetKeyDown(toggleKey)) {
            inventoryCanvas.enabled = !inventoryCanvas.enabled;

            if (inventoryCanvas.enabled) {
                RefreshInventory();
            }
        }

        if (!inventoryCanvas.enabled) {
            return;
        }

        // Keyboard shortcuts for the tabs
        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            ShowCategory(ItemCategory.Items);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) {
            ShowCategory(ItemCategory.Equipment);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) {
            ShowCategory(ItemCategory.KeyItems);
        }

        // Temporary: prints what the mouse click actually hits
        if (Input.GetMouseButtonDown(0)) {
            LogClickTarget();
        }
    }

    private void LogClickTarget() {
        if (EventSystem.current == null) {
            Debug.Log("Click hit: no EventSystem in the scene");
            return;
        }

        PointerEventData data = new PointerEventData(EventSystem.current);
        data.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);

        if (results.Count == 0) {
            Debug.Log("Click hit: nothing");
        }
        else {
            Debug.Log("Click hit: " + results[0].gameObject.name +
                    " (canvas: " + results[0].module.name + ")");
        }
    }
    public void ShowCategory(ItemCategory category) {
        Debug.Log("ShowCategory: " + category + " | stacks in inventory: " +
          (Inventory.Singleton != null ? Inventory.Singleton.GetItems().Count : -1), this);

        currentCategory = category;
        selectedItem = null;

        if (categoryHeaderText != null) {
            categoryHeaderText.text = FormatCategoryName(category);
        }

        ClearDetails();
        RefreshInventory();
    }

    // Turns KeyItems into "Key Items" for the header bar
    private string FormatCategoryName(ItemCategory category) {
        switch (category) {
            case ItemCategory.KeyItems:
                return "Key Items";

            default:
                return category.ToString();
        }
    }

    public void RefreshInventory() {
        if (Inventory.Singleton == null || itemListParent == null || itemRowPrefab == null) {
            return;
        }

        foreach (Transform child in itemListParent) {
            Destroy(child.gameObject);
        }

        foreach (InventoryItem stack in Inventory.Singleton.GetItems()) {
            if (stack.myItem == null || stack.myItem.category != currentCategory) {
                continue;
            }

            InventorySlot row = Instantiate(itemRowPrefab, itemListParent);
            row.Initialize(stack, this);
        }

        Debug.Log("Refresh | tab: " + currentCategory);
        UpdateGold();
        UpdateActionButtons();
    }

    public void SelectItem(InventoryItem stack) {
        selectedItem = stack;

        if (stack == null || stack.myItem == null) {
            ClearDetails();
            return;
        }

        if (detailsIcon != null) {
            detailsIcon.sprite = stack.myItem.sprite;
            detailsIcon.enabled = stack.myItem.sprite != null;
        }

        if (detailsName != null) {
            detailsName.text = stack.myItem.name;
        }

        if (detailsDescription != null) {
            detailsDescription.text = stack.myItem.description;
        }

        if (detailsQuantity != null) {
            detailsQuantity.text = "Quantity: " + stack.quantity;
        }

        UpdateActionButtons();
    }

    private void ClearDetails() {
        if (detailsIcon != null) {
            detailsIcon.sprite = null;
            detailsIcon.enabled = false;
        }

        if (detailsName != null) {
            detailsName.text = "";
        }

        if (detailsDescription != null) {
            detailsDescription.text = "";
        }

        if (detailsQuantity != null) {
            detailsQuantity.text = "";
        }

        UpdateActionButtons();
    }

    private void UpdateActionButtons() {
        bool hasSelection = selectedItem != null && selectedItem.myItem != null;

        if (useButton != null) {
            useButton.gameObject.SetActive(
                hasSelection && selectedItem.myItem.itemType == ItemType.HealthPotion
            );
        }
        if (equipButton != null) {
            equipButton.gameObject.SetActive(
                hasSelection &&
                selectedItem.myItem.itemType == ItemType.Equipment &&
                Inventory.IsUsableByCurrentCharacter(selectedItem.myItem)
            );
        }
    }

    private void UseSelectedItem() {
        if (Inventory.Singleton != null && selectedItem != null) {
            Inventory.Singleton.UseItem(selectedItem);
            selectedItem = null;
            ClearDetails();
            RefreshInventory();
        }
    }

    private void EquipSelectedItem() {
        if (Inventory.Singleton != null && selectedItem != null) {
            if (Inventory.Singleton.EquipItem(selectedItem)) {
                selectedItem = null;
                ClearDetails();
                RefreshInventory();
            }
        }
    }

    private void UpdateGold() {
        if (goldText != null && Inventory.Singleton != null) {
            goldText.text = Inventory.Singleton.gold.ToString();
        }
    }
}