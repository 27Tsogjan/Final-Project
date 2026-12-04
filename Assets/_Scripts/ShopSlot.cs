/*  ShopSlot.cs
    Displays one selectable item row in the shop list.

    System is inspired by Final Fantasy VII Rebirth
*/

using UnityEngine;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour
{
    [Header("Row Display")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text priceText;

    [Header("Row Size")]
    [SerializeField] private float rowHeight = 40f;

    private Item myItem;
    private ShopMenu shopMenu;

    public void Initialize(Item item, ShopMenu menu) {
        myItem = item;
        shopMenu = menu;

        // Correct the row's anchor direction.
        RectTransform rowRect = GetComponent<RectTransform>();

        if (rowRect != null) {
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.pivot = new Vector2(0.5f, 1f);
        }

        // Every row needs a height, or the list collapses and never grows tall enough to scroll.
        LayoutElement layout = GetComponent<LayoutElement>();

        if (layout == null) {
            layout = gameObject.AddComponent<LayoutElement>();
        }

        if (layout.preferredHeight < 0f) {
            layout.preferredHeight = rowHeight;
        }

        if (layout.minHeight < 0f) {
            layout.minHeight = rowHeight;
        }

        // Ensure the row's display objects are active.
        if (itemIcon != null) {
            itemIcon.gameObject.SetActive(true);
        }

        if (itemNameText != null) {
            itemNameText.gameObject.SetActive(true);
        }

        if (priceText != null) {
            priceText.gameObject.SetActive(true);
        }

        Button button = GetComponent<Button>();

        if (button != null) {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(SelectItem);
        }

        UpdateDisplay();
    }

    private void UpdateDisplay() {
        if (myItem == null) {
            return;
        }

        if (itemIcon != null) {
            itemIcon.sprite = myItem.sprite;
            itemIcon.enabled = myItem.sprite != null;
        }

        if (itemNameText != null) {
            itemNameText.text = myItem.name;
        }

        if (priceText != null) {
            priceText.text = myItem.buyPrice.ToString();
        }
    }

    private void SelectItem() {
        if (shopMenu != null && myItem != null) {
            shopMenu.SelectItem(myItem);
        }
    }
}