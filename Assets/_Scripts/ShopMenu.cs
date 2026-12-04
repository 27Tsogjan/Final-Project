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
    [SerializeField] private Button foodButton;
    [SerializeField] private Button monsterDropsButtonutton;
    [SerializeField] private Text categoryHeaderText;

    [Header("Shop Item Details")]
    [SerializeField] private Text goldText;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text itemDescriptionText;
    [SerializeField] private Text itemPriceText;
    [SerializeField] private Image itemIcon;

    [Header("Shop Buttons")]
    [SerializeField] private Button buyButton;

    [Header("Other Menus")]
    [SerializeField] private PauseMenu pauseMenu;

    [Header("Shop Stock")]
    [SerializeField] private Item[] shopItems;

    [Header("Shop Controls")]
    [SerializeField] private KeyCode toggleKey = KeyCode.U;

    [Header("Equip After Purchase")]
    [SerializeField] private GameObject equipPromptPanel;
    [SerializeField] private Button equipNowButton;
    [SerializeField] private Button keepInInventoryButton;

    [Header("Use After Purchase")]
    [SerializeField] private GameObject usePromptPanel;
    [SerializeField] private Button useNowButton;
    [SerializeField] private Button keepItemButton;

    private Item pendingEquipItem;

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

        if (itemsButton != null) {
            itemsButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Items); });
        }

        if (equipmentButton != null) {
            equipmentButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Equipment); });
        }

        if (foodButton != null) {
            foodButton.onClick.AddListener(delegate { ShowCategory(ItemCategory.Food); });
        }

        if (shopCanvas != null) {
            shopCanvas.enabled = false;
        }

        if (equipNowButton != null) {
            equipNowButton.onClick.AddListener(EquipPurchasedItem);
        }

        if (keepInInventoryButton != null) {
            keepInInventoryButton.onClick.AddListener(KeepPurchasedItem);
        }

        if (equipPromptPanel != null) {
            equipPromptPanel.SetActive(false);
        }

        if (useNowButton != null) {
            useNowButton.onClick.AddListener(UsePurchasedItem);
        }

        if (keepItemButton != null) {
            keepItemButton.onClick.AddListener(KeepPurchasedItem);
        }

        if (usePromptPanel != null) {
            usePromptPanel.SetActive(false);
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
        if (GameManager.Instance != null && GameManager.Instance.GameIsOver) {
            return;
        }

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

        // Don't open the shop while the inventory or pause menu is open
        if (InventoryToggle.IsOpen || (pauseMenu != null && pauseMenu.IsPauseMenuOpen)) {
            return;
        }

        // Remember whether the pause menu was showing so closing the shop can put it back
        pauseMenuWasOpen = pauseMenu != null && pauseMenu.pauseMenu != null && pauseMenu.pauseMenu.activeSelf;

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

    private void RefreshList() {
        if (itemListParent == null || itemRowPrefab == null) {
            return;
        }

        foreach (Transform child in itemListParent) {
            // Hide first so the layout ignores the old rows right away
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

            if (!Inventory.IsUsableByCurrentCharacter(item)) {
                continue;
            }

            ShopSlot row = Instantiate(itemRowPrefab, itemListParent);
            row.Initialize(item, this);
        }

        RectTransform contentRect = itemListParent as RectTransform;

        Canvas.ForceUpdateCanvases();

        if (contentRect != null) {
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
        }

        Canvas.ForceUpdateCanvases();

        // Start every tab at the top of its list
        ScrollRect scroll = itemListParent.GetComponentInParent<ScrollRect>();

        if (scroll != null) {
            scroll.verticalNormalizedPosition = 1f;
        }
    }
    
    private bool CanAfford(Item item) {
        return (item != null && Inventory.Singleton != null && Inventory.Singleton.gold >= item.buyPrice);
    }

    private void BuySelectedItem() {
        if (selectedItem == null || Inventory.Singleton == null) {
            return;
        }

        if (!CanAfford(selectedItem)) {
            Debug.Log("Not enough gold!");
            return;
        }

        Item purchasedItem = selectedItem;

        bool added = Inventory.Singleton.AddItem(purchasedItem);

        if (added) {
            Inventory.Singleton.gold -= purchasedItem.buyPrice;

            UpdateGold();

            Debug.Log("Purchased " + purchasedItem.name);

            // Ask whether the player wants to equip purchased equipment
            if (purchasedItem.itemType == ItemType.Equipment) {
                pendingEquipItem = purchasedItem;

                if (equipPromptPanel != null) {
                    equipPromptPanel.SetActive(true);
                }

                if (buyButton != null) {
                    buyButton.interactable = false;
                }
            }

            // Ask whether the player wants to use a purchased recovery item
            else if (purchasedItem.itemType == ItemType.Recovery) {
                pendingEquipItem = purchasedItem;

                if (usePromptPanel != null) {
                    usePromptPanel.SetActive(true);
                }

                if (buyButton != null) {
                    buyButton.interactable = false;
                }
            }

            else if (buyButton != null) {
                buyButton.interactable = CanAfford(selectedItem);
            }
        }
        else {
            Debug.Log("Could not purchase item. Inventory may be full.");
        }
    }
    private void UsePurchasedItem() {
        if (pendingEquipItem == null || Inventory.Singleton == null) {
            return;
        }

        InventoryItem purchasedStack = null;

        foreach (InventoryItem stack in Inventory.Singleton.GetItems()) {
            if (stack.myItem == pendingEquipItem) {
                purchasedStack = stack;
                break;
            }
        }

        if (purchasedStack == null) {
            Debug.LogWarning("Purchased item could not be found in inventory.");
            return;
        }

        if (Inventory.Singleton.UseItem(purchasedStack)) {
            Debug.Log("Used " + pendingEquipItem.name);

            pendingEquipItem = null;

            if (usePromptPanel != null) {
                usePromptPanel.SetActive(false);
            }

            if (buyButton != null) {
                buyButton.interactable = CanAfford(selectedItem);
            }
        }
    }
    
    private void EquipPurchasedItem() {
        if (pendingEquipItem == null || Inventory.Singleton == null) {
            return;
        }

        InventoryItem purchasedStack = null;

        foreach (InventoryItem stack in Inventory.Singleton.GetItems()) {
            if (stack.myItem == pendingEquipItem) {
                purchasedStack = stack;
                break;
            }
        }

        if (purchasedStack == null) {
            Debug.LogWarning("Purchased equipment could not be found in inventory.");
            return;
        }

        if (Inventory.Singleton.EquipItem(purchasedStack)) {
            Debug.Log("Equipped " + pendingEquipItem.name);

            pendingEquipItem = null;

            if (equipPromptPanel != null) {
                equipPromptPanel.SetActive(false);
            }

            if (buyButton != null) {
                buyButton.interactable = CanAfford(selectedItem);
            }
        }
    }

    private void KeepPurchasedItem() {
        pendingEquipItem = null;

        if (equipPromptPanel != null) {
            equipPromptPanel.SetActive(false);
        }

        if (usePromptPanel != null) {
            usePromptPanel.SetActive(false);
        }

        if (buyButton != null) {
            buyButton.interactable = CanAfford(selectedItem);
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
            buyButton.interactable = CanAfford(selectedItem);
        }
    }

    public void UpdateGold() {
        if (goldText != null && Inventory.Singleton != null) {
            goldText.text = Inventory.Singleton.gold.ToString();
        }
    }
}