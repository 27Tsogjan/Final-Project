/*  InventoryItem.cs
    Stores an item and the quantity held in its inventory stack.

    System is inspired by Final Fantasy VII Rebirth
*/

using System;
using UnityEngine;

[Serializable]
public class InventoryItem
{
    public Item myItem;
    public int quantity;

    public InventoryItem(Item item, int amount = 1) {
        myItem = item;
        quantity = amount;
    }
}