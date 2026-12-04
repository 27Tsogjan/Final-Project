/*  Item.cs
    Defines the items that can be stored in the inventory.
    
    System is inspired by Final Fantasy VII Rebirth
*/

using UnityEngine;

// Equipment slots
public enum SlotTag { None, Head, Chest, Shield, Weapon }
public enum ItemType { None, Recovery, Equipment, Key, Coin, MonsterDrops }
public enum ItemCategory { Items, Equipment, KeyItems, Food, MonsterDrops }
public enum CharacterClass { Any, Knight, Archer }

[CreateAssetMenu(menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite sprite;
    public string description;

    [Header("Item Type")]
    public ItemType itemType;

    [Header("Inventory Category")]
    public ItemCategory category;

    [Header("Equipment")]
    public SlotTag itemTag;
    public CharacterClass usableBy = CharacterClass.Any;
    public GameObject equipmentPrefab;

    [Header("Potion Effects")]
    public int healthRestore = 5;

    [Header("Regeneration (set Duration above 0 to make this a regen potion)")]
    public float regenDuration = 0f;
    public float regenTickInterval = 1f;
    public int regenAmountPerTick = 1;

    [Header("Currency")]
    public int goldValue = 1;

    [Header("Shop Prices")]
    public int buyPrice = 30;
    public int sellPrice = 15;

    [Header("Equipment Stats")]
    public int defenseBonus;
    public int attackBonus;
    public int healthBonus;

    [Header("Item Settings")]
    public bool isConsumable;
}