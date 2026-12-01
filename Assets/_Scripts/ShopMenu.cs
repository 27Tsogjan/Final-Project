/*  ShopMenu.cs
    Manages the shop menu, item selection, and purchasing items.

    Uses Inventory UI.
*/

using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    // Other scripts can check this to block other menus while the shop is open
    public static bool IsOpen { get; private set; }

    [Header("Shop Canvas")]
    [SerializeField] private Canvas shopCanvas;

    [Header("Shop List")]
    [SerializeField] private Transform itemListParent;
    [SerializeField] private ShopSlot itemRowPrefab;

    [Header("Category Tabs")]
    [SerializeField] private Button itemsButton;
    [SerializeField] private Button equipmentButton;
    [SerializeField] private Text categoryHeaderText;

    [Header("Shop Item Details")]
    [SerializeField] private Text goldText;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text itemDescriptionText;
    [SerializeField] private Text itemPriceText;
    [SerializeField] private Image itemIcon;

    [Header("Shop Buttons")]
    [SerializeField] private Button buyButton;
    [SerializeField] private Button closeButton;

    [Header("Other Menus")]
    [SerializeField] private PauseMenu pauseMenu;

    [Header("Shop Stock")]
    [SerializeField] private Item[] shopItems;

    [Header("Shop Controls")]
    [SerializeField] private KeyCode toggleKey = KeyCode.U;

    private ItemCategory currentCategory = ItemCategory.Items;
    private Item selectedItem;
    private float previousTimeScale = 1f;
    private bool pauseMenuWasOpen;

    private void Awake() {
        // Find the canvas by itself if the field was left empty
        if (shopCanvas == null) {
            shopCanvas = GetComponentInChildren<Canvas>(true);
        }

        if (shopCanvas != null) {
            shopCanvas.enabled = false;
        }
    }

    private void Start() {
        if (buyButton != null) {
            buyButton.onClick.AddListener(BuySelectedItem);
        }

        if (closeButton != null) {
            closeButton.onClick.AddListener(CloseShop);
        }

        if (itemsButton != null) {
            itemsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Items); });
        }

        if (equipmentButton != null) {
            equipmentButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Equipment); });
        }

        if (shopCanvas != null) {
            shopCanvas.enabled = false;
        }

        ClearSelection();
    }

    // Never leave the game frozen if this object is disabled or destroyed while open
    private void OnDisable() {
        if (IsOpen) {
            Time.timeScale = previousTimeScale;
        }

        IsOpen = false;
    }

    private void Update() {
        if (!Input.GetKeyDown(toggleKey)) {
            return;
        }

        if (IsOpen) {
            CloseShop();
        }
        else {
            OpenShop();
        }
    }

    public void OpenShop() {
        if (shopCanvas == null || IsOpen) {
            return;
        }

        // Don't stack the shop on top of the inventory menu
        if (InventoryToggle.IsOpen) {
            return;
        }

        // Remember whether the pause menu was showing so closing the shop can put it back
        pauseMenuWasOpen = pauseMenu != null &&
                           pauseMenu.pauseMenu != null &&
                           pauseMenu.pauseMenu.activeSelf;

        if (pauseMenuWasOpen) {
            pauseMenu.pauseMenu.SetActive(false);
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        shopCanvas.enabled = true;
        IsOpen = true;

        UpdateGold();
        ShowCategory(ItemCategory.Items);
    }

    public void CloseShop() {
        if (!IsOpen) {
            return;
        }

        if (shopCanvas != null) {
            shopCanvas.enabled = false;
        }

        IsOpen = false;
        ClearSelection();

        // Back to whatever it was before: running, or paused by the pause menu
        Time.timeScale = previousTimeScale;

        if (pauseMenuWasOpen && pauseMenu != null && pauseMenu.pauseMenu != null) {
            pauseMenu.pauseMenu.SetActive(true);
        }

        pauseMenuWasOpen = false;
    }

    public void ShowCategory(ItemCategory category) {
        currentCategory = category;

        if (categoryHeaderText != null) {
            categoryHeaderText.text = category.ToString();
        }

        ClearSelection();
        RefreshList();
    }

    private void RefreshList() {
        if (itemListParent == null || itemRowPrefab == null) {
            return;
        }

        foreach (Transform child in itemListParent) {
            // Hide first so the layout ignores old rows right away
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        if (shopItems == null) {
            return;
        }

        foreach (Item item in shopItems) {
            if (item == null || item.category != currentCategory) {
                continue;
            }

            // Only sell gear the current character can actually use
            if (!Inventory.IsUsableByCurrentCharacter(item)) {
                continue;
            }

            ShopSlot row = Instantiate(itemRowPrefab, itemListParent);
            row.Initialize(item, this);
        }
    }

    public void SelectItem(Item item) {
        if (item == null) {
            ClearSelection();
            return;
        }

        selectedItem = item;

        if (itemIcon != null) {
            itemIcon.sprite = item.sprite;
            itemIcon.enabled = item.sprite != null;
        }

        if (itemNameText != null) {
            itemNameText.text = item.name;
        }

        if (itemDescriptionText != null) {
            itemDescriptionText.text = item.description;
        }

        if (itemPriceText != null) {
            itemPriceText.text = item.buyPrice + " Gold";
        }

        if (buyButton != null) {
            buyButton.interactable = CanAfford(item);
        }
    }

    private bool CanAfford(Item item) {
        return item != null &&
               Inventory.Singleton != null &&
               Inventory.Singleton.gold >= item.buyPrice;
    }

    private void BuySelectedItem() {
        if (selectedItem == null || Inventory.Singleton == null) {
            return;
        }

        if (!CanAfford(selectedItem)) {
            Debug.Log("Not enough gold!");
            return;
        }

        bool added = Inventory.Singleton.AddItem(selectedItem);

        if (added) {
            Inventory.Singleton.gold -= selectedItem.buyPrice;

            UpdateGold();

            if (buyButton != null) {
                buyButton.interactable = CanAfford(selectedItem);
            }

            Debug.Log("Purchased " + selectedItem.name);
        }
        else {
            Debug.Log("Could not purchase item. Inventory may be full.");
        }
    }

    private void ClearSelection() {
        selectedItem = null;

        if (itemIcon != null) {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }

        if (itemNameText != null) {
            itemNameText.text = "";
        }

        if (itemDescriptionText != null) {
            itemDescriptionText.text = "";
        }

        if (itemPriceText != null) {
            itemPriceText.text = "";
        }

        if (buyButton != null) {
            buyButton.interactable = false;
        }
    }

    public void UpdateGold() {
        if (goldText != null && Inventory.Singleton != null) {
            goldText.text = Inventory.Singleton.gold.ToString();
        }
    }
}