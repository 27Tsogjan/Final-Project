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

    private Item myItem;
    private ShopMenu shopMenu;

    public void Initialize(Item item, ShopMenu menu) {
        myItem = item;
        shopMenu = menu;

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