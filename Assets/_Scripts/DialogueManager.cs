/*  DialogueManager.cs
    Displays dialogue and controls the dialogue UI.

    Reference:
    Redstoneinvente Game Studio. "Unity Dialogue System Tutorial: Linear Story Telling (C#)" YouTube.
    https://www.youtube.com/watch?v=GqzinfLEg9U

    Adapted for this game project.
*/

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    public TMP_Text title;
    public TMP_Text content;

    public float characterDelay = 0.1f;
    public float punctuationDelay = 0.5f;

    public int maxWords = 20;                   // placeholder

    public bool moveNext;
    public GameObject moveNextButton;

    public GameObject skipButton;

    public Canvas dialogueCanvas;

    private bool isShowing = false;
    private bool skipRequested = false;

    private void Awake() {
        instance = this;
    }

    public void MoveNext() {
        moveNext = true;
    }

    // Called by the Skip button. Jumps straight to the end of the current conversation.
    public void SkipDialogue() {
        if (!isShowing) {
            return;
        }

        skipRequested = true;
    }

    public void ShowDialogue(NPCManager nPCManager) {
        if (isShowing || nPCManager == null || nPCManager.CurrentDialogue == null) {
            return;
        }

        isShowing = true;
        StartCoroutine(ShowDialogueC(nPCManager));
    }

    IEnumerator ShowDialogueC(NPCManager nPCManager) {
        moveNext = false;

        title.text = nPCManager.CurrentDialogue.title;
        content.text = "";

        dialogueCanvas.enabled = true;

        foreach (char character in nPCManager.CurrentDialogue.lines) {
            content.text += character;
            yield return new WaitForSeconds(IsPunctuation(character) ? punctuationDelay : characterDelay);

            if (skipRequested) {
                break;
            }

            if (content.textInfo.wordCount >= maxWords && (character == ' ' || IsPunctuation(character) || character == ',')) {
                moveNextButton.SetActive(true);
                yield return new WaitUntil(() => moveNext || skipRequested);

                if (skipRequested) {
                break;
                }

                content.text = "";
                moveNextButton.SetActive(false);
                moveNext = false;
            }
        }

        if (!skipRequested) {
            moveNextButton.SetActive(true);
            yield return new WaitUntil(() => moveNext);
        }

        content.text = "";
        moveNextButton.SetActive(false);
        moveNext = false;
        skipRequested = false;

        dialogueCanvas.enabled = false;

        isShowing = false;
        nPCManager.MoveNext();
    }

    bool IsPunctuation(char character) {
        return character == '.' || character == '?' || character == '!';
    }
}
