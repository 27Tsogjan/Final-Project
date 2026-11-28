/*  PickupNotification.cs
    Notification that displays when an item is picked up.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickupNotification : MonoBehaviour {
    public static PickupNotification Instance;

    public TMP_Text notificationText;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        if (notificationText != null) {
            notificationText.gameObject.SetActive(false);
        }
    }

    public void ShowNotification(string message) {
        if (notificationText == null) {
            return;
        }

        notificationText.text = message;
        notificationText.gameObject.SetActive(true);

        CancelInvoke("HideNotification");
        Invoke("HideNotification", 2f);
    }

    private void HideNotification() {
        if (notificationText != null) {
            notificationText.gameObject.SetActive(false);
        }
    }
}