/*  Inventory.cs
    Manages inventory items, item stacks, gold, and equipment.

    System is inspired by Final Fantasy VII Rebirth
*/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public static Inventory Singleton;
    public static CharacterClass CurrentCharacter { get; private set; } = CharacterClass.Knight;

    [Header("Inventory")]
    [SerializeField] private int maxItemStacks = 12;

    [Header("Item List")]
    [SerializeField] private Item[] items;

    [Header("Debug")]
    [SerializeField] private Button giveItemBtn;

    [Header("Inventory Audio")]
    public AudioClip equipSFX;
    public AudioClip unequipSFX;

    [Header("Equipment Points")]
    public Transform headEquipmentPoint;
    public Transform chestEquipmentPoint;
    public Transform shieldEquipmentPoint;
    public Transform weaponEquipmentPoint;

    private List<InventoryItem> inventoryItems = new List<InventoryItem>();

    private Dictionary<SlotTag, Item> equippedItems = new Dictionary<SlotTag, Item>();
    private Dictionary<SlotTag, GameObject> equippedObjects = new Dictionary<SlotTag, GameObject>();

    public Item LastSpawnedItem { get; private set; }

    public int gold;
    public int totalAttack;
    public int totalHealth;

    private void Awake() {
        Singleton = this;

        if (giveItemBtn != null) {
            giveItemBtn.onClick.AddListener(delegate { SpawnInventoryItem(); });
        }
    }

    // Tells the inventory which character was picked (0 = Knight, 1 = Archer)
    public static void SetCharacter(int characterIndex) {
        CurrentCharacter = characterIndex == 1 ? CharacterClass.Archer : CharacterClass.Knight;
    }

    // Items marked Any can be used by everyone, otherwise the class must match
    public static bool IsUsableByCurrentCharacter(Item item) {
        return item != null &&
            (item.usableBy == CharacterClass.Any || item.usableBy == CurrentCharacter);
    }

    public bool SpawnInventoryItem(Item item = null) {
        Item selectedItem = item;

        if (selectedItem == null) {
            if (items == null || items.Length == 0) {
                Debug.LogWarning("No items assigned to the inventory item list.");
                return false;
            }

            // Only roll items the current character can actually use
            List<Item> pool = new List<Item>();

            foreach (Item candidate in items) {
                if (IsUsableByCurrentCharacter(candidate)) {
                    pool.Add(candidate);
                }
            }

            if (pool.Count == 0) {
                Debug.LogWarning("No items in the list can be used by " + CurrentCharacter);
                return false;
            }

            selectedItem = pool[Random.Range(0, pool.Count)];
        }
        else if (!IsUsableByCurrentCharacter(selectedItem)) {
            Debug.Log("Blocked " + selectedItem.name + ": can't be used by " + CurrentCharacter);
            return false;
        }

        bool added = AddItem(selectedItem);

        if (added) {
            LastSpawnedItem = selectedItem;
        }

        return added;
    }

    public bool AddItem(Item item, int amount = 1) {
        if (item == null || amount <= 0) {
            return false;
        }

        // Last line of defense: nothing can add the wrong class's gear
        if (!IsUsableByCurrentCharacter(item)) {
            Debug.Log("Blocked " + item.name + ": can't be used by " + CurrentCharacter);
            return false;
        }

        if (item.itemType == ItemType.Coin) {
            gold += item.goldValue * amount;
            RefreshMenu();
            return true;
        }

        foreach (InventoryItem stack in inventoryItems) {
            if (stack.myItem == item) {
                stack.quantity += amount;
                RefreshMenu();
                return true;
            }
        }

        if (inventoryItems.Count >= maxItemStacks) {
            Debug.Log("Inventory is full.");
            return false;
        }

        inventoryItems.Add(new InventoryItem(item, amount));

        RefreshMenu();
        return true;
    }

    public void AddGold(int amount) {
        if (amount <= 0) {
            return;
        }

        gold += amount;
        RefreshMenu();
    }

    public bool HasItem(Item item) {
        if (item == null) {
            return false;
        }

        foreach (InventoryItem stack in inventoryItems) {
            if (stack.myItem == item && stack.quantity > 0) {
                return true;
            }
        }

        return false;
    }
    public void SaveToCheckpoint() {
        Checkpoint.itemList.Clear();
        Checkpoint.itemAmounts.Clear();
        Checkpoint.equipped.Clear();

        foreach (InventoryItem stack in inventoryItems) {
            Checkpoint.itemList.Add(stack.myItem);
            Checkpoint.itemAmounts.Add(stack.quantity);
        }

        foreach (Item item in equippedItems.Values) {
            if (item != null) {
                Checkpoint.equipped.Add(item);
            }
        }

        Checkpoint.gold = gold;
    }

    public void LoadFromCheckpoint() {
        gold = Checkpoint.gold;

        for (int i = 0; i < Checkpoint.itemList.Count; i++) {
            AddItem(Checkpoint.itemList[i], Checkpoint.itemAmounts[i]);
        }

        // Put equipped gear back on
        foreach (Item item in Checkpoint.equipped) {
            if (!AddItem(item)) {
                continue;
            }

            foreach (InventoryItem stack in inventoryItems) {
                if (stack.myItem == item) {
                    EquipItem(stack);
                    break;
                }
            }
        }

        RefreshMenu();
    }

    public bool CanAddItem(Item item) {
        if (item == null || !IsUsableByCurrentCharacter(item)) {
            return false;
        }

        if (item.itemType == ItemType.Coin) {
            return true;
        }

        foreach (InventoryItem stack in inventoryItems) {
            if (stack.myItem == item) {
                return true;
            }
        }

        return inventoryItems.Count < maxItemStacks;
    }

    public List<InventoryItem> GetItems() {
        return inventoryItems;
    }

    public void RemoveItem(InventoryItem stack, int amount = 1) {
        if (stack == null || amount <= 0) {
            return;
        }

        stack.quantity -= amount;

        if (stack.quantity <= 0) {
            inventoryItems.Remove(stack);
        }

        RefreshMenu();
    }

    public bool UseItem(InventoryItem stack) {
        if (stack == null || stack.myItem == null) {
            return false;
        }

        if (stack.myItem.itemType == ItemType.Recovery) {
            PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

            if (playerHealth == null) {
                return false;
            }

            Item potion = stack.myItem;
            bool used;

            if (potion.regenDuration > 0f) {
                used = playerHealth.StartRegen(potion.regenAmountPerTick, potion.regenTickInterval, potion.regenDuration);
            }
            else {
                used = playerHealth.RestoreHealth(potion.healthRestore);
            }

            if (!used) {
                ShowError("Your health is already full.");
                return false;
            }

            string potionName = potion.name;
            RemoveItem(stack);
            ShowMessage("Used " + potionName + "!");

            MidBoss midBoss = FindObjectOfType<MidBoss>();

            if (midBoss != null) {
                midBoss.TryAwardBossKey();
            }

            return true;
        }

        return false;
    }
    
    public bool EquipItem(InventoryItem stack) {
        if (stack == null || stack.myItem == null) {
            return false;
        }

        Item item = stack.myItem;
        SlotTag tag = item.itemTag;

        if (item.itemType != ItemType.Equipment || tag == SlotTag.None) {
            return false;
        }

        if (!IsUsableByCurrentCharacter(item)) {
            Debug.Log(item.name + " can't be equipped by " + CurrentCharacter);
            return false;
        }

        Transform equipmentPoint = GetEquipmentPoint(tag);

        if (equipmentPoint == null) {
            Debug.LogWarning("No equipment point assigned for " + tag);
            return false;
        }

        if (equippedItems.ContainsKey(tag)) {
            Item previousItem = equippedItems[tag];

            if (!AddItem(previousItem)) {
                return false;
            }

            if (equippedObjects.ContainsKey(tag) && equippedObjects[tag] != null) {
                Destroy(equippedObjects[tag]);
            }

            equippedItems.Remove(tag);
            equippedObjects.Remove(tag);
        }

        GameObject newEquipment = null;

        if (item.equipmentPrefab != null) {
            newEquipment = Instantiate(item.equipmentPrefab, equipmentPoint.position, equipmentPoint.rotation, equipmentPoint);
        }

        equippedItems[tag] = item;
        equippedObjects[tag] = newEquipment;

        RemoveItem(stack);
        UpdateEquipmentStats();

        if (SoundManager.Instance != null && equipSFX != null) {
            SoundManager.Instance.Play(equipSFX);
        }

        ShowMessage("Equipped " + item.name + "!");

        return true;
    }

    private Transform GetEquipmentPoint(SlotTag tag) {
        switch (tag) {
            case SlotTag.Head:
                return headEquipmentPoint;

            case SlotTag.Chest:
                return chestEquipmentPoint;

            case SlotTag.Shield:
                return shieldEquipmentPoint;

            case SlotTag.Weapon:
                return weaponEquipmentPoint;

            default:
                return null;
        }
    }

    public void UpdateEquipmentStats() {
        totalAttack = 0;
        totalHealth = 0;

        foreach (Item item in equippedItems.Values) {
            if (item == null) {
                continue;
            }

            totalAttack += item.attackBonus;
            totalHealth += item.healthBonus;
        }

        PlayerHealth playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth != null) {
            playerHealth.UpdateEquipmentBonuses(totalHealth);
        }
    }

    private void RefreshMenu() {
        InventoryToggle menu = FindObjectOfType<InventoryToggle>();

        if (menu != null) {
            menu.RefreshInventory();
        }
    }

    private void ShowMessage(string message) {
        if (PickupNotification.Instance != null) {
            PickupNotification.Instance.ShowNotification(message);
        }
    }

    private void ShowError(string message) {
        if (FeedbackNotification.Instance != null) {
            FeedbackNotification.Instance.ShowMessage(message);
        }
    }
}