/*  ItemCreator.cs
    Editor tool that creates the equipment Item assets in one click.

    Put this file in a folder named "Editor" (Assets/Editor/ItemCreator.cs).
    It must not sit in _Scripts, or the WebGL build will fail.

    Menu: Tools > Items > Create Equipment Items
          Tools > Items > Add All Items To Inventory List
*/

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ItemCreator
{
    private const string RootFolder = "Assets/Items";

    private class ItemDef
    {
        public string name;
        public string folder;
        public SlotTag tag;
        public string description;
        public int defense;
        public int attack;
        public int health;
        public int price;

        public ItemDef(string name, string folder, SlotTag tag, string description, int defense, int attack, int health, int price) {
            this.name = name;
            this.folder = folder;
            this.tag = tag;
            this.description = description;
            this.defense = defense;
            this.attack = attack;
            this.health = health;
            this.price = price;
        }
    }

    // Change the numbers here to rebalance. Order: defense, attack, health, price.
    private static readonly ItemDef[] defs = {
        // Armor (Chest slot)
        new ItemDef("Wooden Armor",   "Armor",   SlotTag.Chest,  "Light armor carved from wood.",       1, 0, 1, 20),
        new ItemDef("Leather Armor",  "Armor",   SlotTag.Chest,  "Flexible armor made of tanned hide.", 2, 0, 2, 40),
        new ItemDef("Iron Armor",     "Armor",   SlotTag.Chest,  "Heavy armor forged from iron.",       3, 0, 3, 80),

        // Headgear (Head slot)
        new ItemDef("Cloth Hat",      "Head",    SlotTag.Head,   "A simple hat made of cloth.",         0, 0, 1, 10),
        new ItemDef("Iron Helmet", "Head",    SlotTag.Head,   "A helmet made of iron.",  1, 0, 1, 25),
        new ItemDef("Golden Helmet",    "Head",    SlotTag.Head,   "A sturdy helmet forged from gold.",   2, 0, 2, 50),

        // Shields (Shield slot)
        new ItemDef("Wooden Shield",  "Shields", SlotTag.Shield, "A basic shield made of wood.",        1, 0, 0, 20),
        new ItemDef("Iron Shield",    "Shields", SlotTag.Shield, "A heavy shield forged from iron.",    2, 0, 1, 60),

        // Swords (Weapon slot)
        new ItemDef("Wooden Sword",   "Weapons", SlotTag.Weapon, "A training sword made of wood.",      0, 1, 0, 15),
        new ItemDef("Iron Sword",     "Weapons", SlotTag.Weapon, "A reliable sword forged from iron.",  0, 2, 0, 50),
        new ItemDef("Golden Sword",   "Weapons", SlotTag.Weapon, "A gleaming sword of pure gold.",      0, 3, 0, 120),

        // Bows (Weapon slot)
        new ItemDef("Wooden Bow",     "Weapons", SlotTag.Weapon, "A simple bow made of wood.",          0, 1, 0, 15),
        new ItemDef("Iron Bow",       "Weapons", SlotTag.Weapon, "A strong bow reinforced with iron.",  0, 2, 0, 50),
        new ItemDef("Golden Bow",     "Weapons", SlotTag.Weapon, "A graceful bow trimmed with gold.",   0, 3, 0, 120),
    };

    [MenuItem("Tools/Items/Create Equipment Items")]
    public static void CreateEquipmentItems() {
        EnsureFolder(RootFolder);

        int created = 0;
        int skipped = 0;
        int withSprite = 0;

        foreach (ItemDef def in defs) {
            string folder = RootFolder + "/" + def.folder;
            EnsureFolder(folder);

            string path = folder + "/" + def.name + ".asset";

            // Never overwrite an item you already created or edited
            if (AssetDatabase.LoadAssetAtPath<Item>(path) != null) {
                skipped++;
                continue;
            }

            Item item = ScriptableObject.CreateInstance<Item>();
            item.description = def.description;
            item.itemType = ItemType.Equipment;
            item.category = ItemCategory.Equipment;
            item.itemTag = def.tag;
            item.defenseBonus = def.defense;
            item.attackBonus = def.attack;
            item.healthBonus = def.health;
            item.buyPrice = def.price;
            item.sellPrice = def.price / 2;
            item.sprite = FindSprite(def.name);

            if (item.sprite != null) {
                withSprite++;
            }

            AssetDatabase.CreateAsset(item, path);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Items created: " + created + ", skipped (already exist): " + skipped +
                  ", sprites matched by name: " + withSprite);
    }

    [MenuItem("Tools/Items/Add All Items To Inventory List")]
    public static void AddAllItemsToInventory() {
        Inventory inventory = Object.FindObjectOfType<Inventory>();

        if (inventory == null) {
            Debug.LogWarning("No Inventory found in the open scene. Open your game scene first.");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Item", new[] { RootFolder });

        SerializedObject serialized = new SerializedObject(inventory);
        SerializedProperty list = serialized.FindProperty("items");

        list.arraySize = guids.Length;

        for (int i = 0; i < guids.Length; i++) {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            list.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<Item>(path);
        }

        serialized.ApplyModifiedProperties();
        EditorUtility.SetDirty(inventory);
        EditorSceneManager.MarkSceneDirty(inventory.gameObject.scene);

        Debug.Log("Inventory Items list now holds " + guids.Length + " items. Save the scene with Ctrl/Cmd+S.");
    }
    
    [MenuItem("Tools/Items/Populate Shop Equipment")]
    public static void PopulateShopEquipment() {
        ShopMenu shopMenu = Object.FindObjectOfType<ShopMenu>();

        if (shopMenu == null) {
            Debug.LogWarning("No ShopMenu found in the open scene.");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Item", new[] { RootFolder });

        System.Collections.Generic.List<Item> equipmentItems =
            new System.Collections.Generic.List<Item>();

        foreach (string guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Item item = AssetDatabase.LoadAssetAtPath<Item>(path);

            if (item != null && item.itemType == ItemType.Equipment) {
                equipmentItems.Add(item);
            }
        }

        equipmentItems.Sort((a, b) => string.Compare(a.name, b.name));

        SerializedObject serialized = new SerializedObject(shopMenu);
        SerializedProperty shopList = serialized.FindProperty("shopItems");

        if (shopList == null) {
            Debug.LogError("ShopMenu is missing the shopItems array.");
            return;
        }

        shopList.arraySize = equipmentItems.Count;

        for (int i = 0; i < equipmentItems.Count; i++) {
            shopList.GetArrayElementAtIndex(i).objectReferenceValue = equipmentItems[i];
        }

        serialized.ApplyModifiedProperties();

        EditorUtility.SetDirty(shopMenu);
        EditorSceneManager.MarkSceneDirty(shopMenu.gameObject.scene);

        Debug.Log("Shop populated with " + equipmentItems.Count + " equipment items. Save the scene.");
    }


    private static void EnsureFolder(string path) {
        if (AssetDatabase.IsValidFolder(path)) {
            return;
        }

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folderName = Path.GetFileName(path);

        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folderName);
    }

    // Looks for a sprite whose file name matches the item name,
    // ignoring case, spaces, underscores and dashes (so "wooden_armor.png" matches "Wooden Armor").
    private static Sprite FindSprite(string itemName) {
        string target = Normalize(itemName);
        string[] guids = AssetDatabase.FindAssets("t:Sprite");

        foreach (string guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (Normalize(Path.GetFileNameWithoutExtension(path)) == target) {
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
        }

        return null;
    }

    private static string Normalize(string value) {
        return value.ToLower().Replace(" ", "").Replace("_", "").Replace("-", "");
    }
}