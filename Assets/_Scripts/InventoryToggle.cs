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
    [SerializeField] private PauseMenu pauseMenu;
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
    [SerializeField] private Button foodButton;
    [SerializeField] private Button monsterDropsButton;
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
    [SerializeField] private Button sellButton;

    [Header("Gold")]
    [SerializeField] private Text goldText;

    private ItemCategory currentCategory = ItemCategory.Items;
    private InventoryItem selectedItem;
    private float previousTimeScale = 1f;

    private void Start() {
        if (itemsButton != null) {
            itemsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Items); });
        }

        if (foodButton != null) {
            foodButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Food); });
        }

        if (equipmentButton != null) {
            equipmentButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Equipment); });
        }

        if (monsterDropsButton != null) {
            monsterDropsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.MonsterDrops); });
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

        if (sellButton != null) {
            sellButton.onClick.AddListener(SellSelectedItem);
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
        if (GameManager.Instance != null && GameManager.Instance.GameIsOver) {
            return;
        }
        
        if (inventoryCanvas == null) {
            return;
        }

        // Don't open the inventory while the shop or pause menu is open.
        // Still allow the I key to close the inventory if it is already open.
        if (Input.GetKeyDown(toggleKey)) {
            if (IsOpen) {
                SetMenuOpen(false);
            }
            else if (!ShopMenu.IsOpen &&
                    (pauseMenu == null || !pauseMenu.IsPauseMenuOpen)) {
                SetMenuOpen(true);
            }
        }

        if (!inventoryCanvas.enabled || !useNumberKeys) {
            return;
        }

        // Keyboard shortcuts for the tabs
        if (Input.GetKeyDown(KeyCode.Alpha1)) {
            ShowCategory(ItemCategory.Items);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) {
            ShowCategory(ItemCategory.Food);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) {
            ShowCategory(ItemCategory.Equipment);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4)) {
            ShowCategory(ItemCategory.MonsterDrops);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5)) {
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

private void UpdateActionButtons()
{
    bool hasItem = selectedItem != null && selectedItem.myItem != null;

    if (useButton != null)
    {
        useButton.interactable =
            hasItem &&
            (currentCategory == ItemCategory.Items ||
             currentCategory == ItemCategory.Food);
    }

    if (equipButton != null)
    {
        equipButton.interactable =
            hasItem &&
            currentCategory == ItemCategory.Equipment;
    }

    if (sellButton != null)
    {
        sellButton.interactable =
            hasItem &&
            (currentCategory == ItemCategory.Items ||
             currentCategory == ItemCategory.Food ||
             currentCategory == ItemCategory.Equipment ||
             currentCategory == ItemCategory.MonsterDrops);
    }
}

   // Turns KeyItems into "Key Items" for the header bar
    private string FormatCategoryName(ItemCategory category) {
        switch (category) {
            case ItemCategory.KeyItems:
                return "Key Items";

            case ItemCategory.MonsterDrops:
                return "Monster Drops";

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

    private void SellSelectedItem() {
        if (Inventory.Singleton == null || selectedItem == null || selectedItem.myItem == null) {
            return;
        }

        Item data = selectedItem.myItem;

        if (data.category == ItemCategory.KeyItems || data.sellPrice <= 0) {
            if (FeedbackNotification.Instance != null) {
                FeedbackNotification.Instance.ShowMessage(data.name + " can't be sold.");
            }
            return;
        }

        // Grab these before the item is removed
        string itemName = data.name;
        int price = data.sellPrice;

        Inventory.Singleton.AddGold(price);
        Inventory.Singleton.RemoveItem(selectedItem);

        if (PickupNotification.Instance != null) {
            PickupNotification.Instance.ShowNotification("Sold " + itemName + " for " + price + " gold!");
        }

        // If the stack is empty, clear the selection.
        if (selectedItem.quantity <= 0) {
            selectedItem = null;
            ClearDetails();
        }
        else if (detailsQuantity != null) {
            detailsQuantity.text = "Quantity: " + selectedItem.quantity;
        }

        RefreshInventory();
        UpdateGold();
    }
    private void UpdateGold() {
        if (goldText != null && Inventory.Singleton != null) {
            goldText.text = Inventory.Singleton.gold.ToString();
        }
    }
}