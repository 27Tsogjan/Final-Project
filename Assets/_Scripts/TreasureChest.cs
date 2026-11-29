/*  TreasureChest.cs
    Allows player to open treasure chests.

    Audio files:
    treasureChestOpenSFX
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureChest : Interactable
{
    [Header("Chest Settings")]
    public AudioClip treasureChestOpenSFX;
    public float emptyDelay = 0.5f;   // seconds between opening and showing the empty chest

    [Header("Fallback sprites (only used if there is no Animator)")]
    public Sprite openSprite;
    public Sprite emptySprite;

    public FeedbackNotification feedbackNotification;

    private bool isOpen = false;
    private SpriteRenderer rend;
    private Animator anim;

    private void Reset() {
        interactionMessage = "Press E to open";
    }

    private void Start() {
        rend = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
    }

    public override void Interact() {
        // Prevent opening an already opened chest
        if (isOpen) {
            return;
        }

        if (feedbackNotification == null) {
            feedbackNotification = FeedbackNotification.Instance;
        }

        if (Inventory.Singleton != null) {
            if (!Inventory.Singleton.SpawnInventoryItem()) {
                if (feedbackNotification != null) {
                    feedbackNotification.ShowMessage("Your inventory is full.");
                }
                return;
            }

            if (PickupNotification.Instance != null && Inventory.Singleton.LastSpawnedItem != null) {
                PickupNotification.Instance.ShowNotification("Received " + Inventory.Singleton.LastSpawnedItem.name + "!");
            }
        }
        else {
            Debug.LogWarning("TreasureChest: no Inventory in this scene, so no item was given.");
        }

        OpenChest();
    }

    private void OpenChest() {
        isOpen = true;
        interactionMessage = "Empty";

        if (anim != null) {
            anim.SetTrigger("Open");
        }
        else if (rend != null && openSprite != null) {
            rend.sprite = openSprite;
        }

        if (SoundManager.Instance != null && treasureChestOpenSFX != null) {
            SoundManager.Instance.Play(treasureChestOpenSFX);
        }

        StartCoroutine(ShowEmpty());
    }

    private IEnumerator ShowEmpty() {
        yield return new WaitForSeconds(emptyDelay);

        if (anim != null) {
            anim.SetTrigger("Empty");
        }
        else if (rend != null && emptySprite != null) {
            rend.sprite = emptySprite;
        }
    }
}