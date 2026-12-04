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

        // Correct the row's anchor direction.
        RectTransform rowRect = GetComponent<RectTransform>();

        if (rowRect != null) {
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.pivot = new Vector2(0.5f, 1f);
        }

        // Ensure the row's display objects are active.
        if (itemIcon != null) {
            itemIcon.gameObject.SetActive(true);
        }

        if (itemNameText != null) {
            itemNameText.gameObject.SetActive(true);
        }

        if (quantityText != null) {
            quantityText.gameObject.SetActive(true);
        }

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