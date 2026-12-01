/*  InventoryToggle.cs
    Controls the inventory menu and its item list.
    Pauses the game while the menu is open.

    System is inspired by Final Fantasy VII Rebirth
*/

using UnityEngine;
using UnityEngine.UI;

public class InventoryToggle : MonoBehaviour
{
    // Other scripts can check this to ignore input or block other menus while the inventory is open
    public static bool IsOpen { get; private set; }


    // Kept so PauseMenu.cs and any other script using the older name still compile
    public bool IsInventoryOpen { get { return IsOpen; } }

    [Header("Menu")]
    public Canvas inventoryCanvas;
    public KeyCode toggleKey = KeyCode.I;
    public bool startOpen = false;
    public bool pauseGameWhenOpen = true;
    public bool useNumberKeys = true;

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
    private float previousTimeScale = 1f;

    private void Start() {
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

        ShowCategory(ItemCategory.Items);
        SetMenuOpen(startOpen);
    }

    // Never leave the game frozen if this object is disabled or destroyed while open
    private void OnDisable() {
        if (IsOpen && pauseGameWhenOpen) {
            Time.timeScale = previousTimeScale;
        }

        IsOpen = false;
    }

    private void Update() {
        if (inventoryCanvas == null) {
            return;
        }

        // The inventory can't be opened while the shop is up
        if (Input.GetKeyDown(toggleKey) && !ShopMenu.IsOpen) {
            SetMenuOpen(!inventoryCanvas.enabled);
        }

        if (!inventoryCanvas.enabled || !useNumberKeys) {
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
    }

    private void SetMenuOpen(bool open) {
        if (inventoryCanvas == null) {
            return;
        }

        bool wasOpen = IsOpen;

        inventoryCanvas.enabled = open;
        IsOpen = open;

        if (open) {
            if (!wasOpen && pauseGameWhenOpen) {
                // Remember the old value so another pause (like the pause menu) isn't undone by closing
                previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }

            RefreshInventory();
        }
        else if (wasOpen && pauseGameWhenOpen) {
            Time.timeScale = previousTimeScale;
        }
    }

    public void ShowCategory(ItemCategory category) {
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
            // Hide first so the layout ignores old rows right away (Destroy waits until end of frame)
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        foreach (InventoryItem stack in Inventory.Singleton.GetItems()) {
            if (stack.myItem == null || stack.myItem.category != currentCategory) {
                continue;
            }

            InventorySlot row = Instantiate(itemRowPrefab, itemListParent);
            row.Initialize(stack, this);
        }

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