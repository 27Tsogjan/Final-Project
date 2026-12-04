/*  GateDoor.cs
    Unlocks the final boss door when the player has the required key.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GateDoor : Interactable
{
    public Item requiredKey;
    public string lockedMessage = "You need a key to open this door.";
    public AudioClip openSFX;

    private void Reset() {
        interactionMessage = "Press E to open";
    }

    public override void Interact() {
        bool hasKey = Inventory.Singleton != null && Inventory.Singleton.HasItem(requiredKey);

        if (!hasKey) {
            if (FeedbackNotification.Instance != null) {
                FeedbackNotification.Instance.ShowMessage(lockedMessage);
            }
            return;
        }

        if (SoundManager.Instance != null && openSFX != null) {
            SoundManager.Instance.Play(openSFX);
        }

        if (GameManager.Instance != null) {
            GameManager.Instance.currentProgress = GameManager.StoryProgress.ReachFinalBoss;
        }

        if (RoomManager.Instance != null) {
            RoomManager.Instance.LoadFinalBossRoom();
        }
    }
}
