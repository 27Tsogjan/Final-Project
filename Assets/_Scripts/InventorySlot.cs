/*  InventorySlot.cs
    Displays one selectable item row in the inventory list.

    System is inspired by Final Fantasy VII Rebirth
*/

using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [Header("Row Display")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text quantityText;

    private InventoryItem myItem;
    private InventoryToggle inventoryMenu;

    public void Initialize(InventoryItem item, InventoryToggle menu) {
        myItem = item;
        inventoryMenu = menu;

        Button button = GetComponent<Button>();

        if (button != null) {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(SelectItem);
        }

        UpdateDisplay();
    }

    private void UpdateDisplay() {
        if (myItem == null || myItem.myItem == null) {
            return;
        }

        if (itemIcon != null) {
            itemIcon.sprite = myItem.myItem.sprite;
            itemIcon.enabled = myItem.myItem.sprite != null;
        }

        if (itemNameText != null) {
            itemNameText.text = myItem.myItem.name;
        }

        if (quantityText != null) {
            quantityText.text = myItem.quantity.ToString();
        }
    }

    private void SelectItem() {
        if (inventoryMenu != null && myItem != null) {
            inventoryMenu.SelectItem(myItem);
        }
    }
}