using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public Canvas inventoryCanvas;
    public KeyCode toggleKey = KeyCode.I;
    public bool startOpen = false;

    private void Start() {
        if (inventoryCanvas != null) {
            inventoryCanvas.enabled = startOpen;
        }
    }

    private void Update() {
        if (inventoryCanvas == null || !Input.GetKeyDown(toggleKey)) {
            return;
        }

        // Don't close while an item is stuck to the mouse
        if (inventoryCanvas.enabled && Inventory.carriedItem != null) {
            return;
        }

        inventoryCanvas.enabled = !inventoryCanvas.enabled;
    }
}