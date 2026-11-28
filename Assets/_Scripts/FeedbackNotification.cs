/*  FeedbackNotification.cs
    Allows player to collect items.

    Audio files:
    collectSFX
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FeedbackNotification : MonoBehaviour
{
    public static FeedbackNotification Instance;

    public TMP_Text notificationText;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        if (notificationText != null) {
            notificationText.gameObject.SetActive(false);
        }
    }

    public void ShowMessage(string message) {
        if (notificationText == null) {
            return;
        }

        notificationText.text = message;
        notificationText.gameObject.SetActive(true);

        CancelInvoke("HideMessage");
        Invoke("HideMessage", 2f);
    }

    private void HideMessage() {
        if (notificationText != null) {
            notificationText.gameObject.SetActive(false);
        }
    }
}