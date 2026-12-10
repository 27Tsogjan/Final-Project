using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum LessonType { KillTargets, BlockHits, Evades }

[System.Serializable]
public class LessonStep
{
    public LessonType type;
    public string hint = "Press SPACE to attack";
    public int amount = 2;      // blocks or evades needed
    public Enemy[] targets;     // used by KillTargets
}

public class TutorialManager : MonoBehaviour
{
    public LessonStep[] steps;
    public TMP_Text hintText;
    public GameObject barrier;
    public string completeMessage = "Well done! Keep moving east.";

    private int blockCount;

    private void OnEnable() {
        if (barrier != null) {
            barrier.SetActive(true);
        }

        StartCoroutine(RunLesson());
    }

    private void OnDisable() {
        Block.Blocked -= OnBlocked;
        HideHint();
    }

    private IEnumerator RunLesson() {
        // Let the section's story dialogue start, then wait for it to finish
        yield return new WaitForSeconds(0.4f);

        while (DialogueManager.instance != null &&
               DialogueManager.instance.dialogueCanvas != null &&
               DialogueManager.instance.dialogueCanvas.enabled) {
            yield return null;
        }

        foreach (LessonStep step in steps) {
            ShowHint(step.hint);

            switch (step.type) {
                case LessonType.KillTargets:
                    yield return StartCoroutine(WaitForKills(step));
                    break;
                case LessonType.BlockHits:
                    yield return StartCoroutine(WaitForBlocks(step));
                    break;
                case LessonType.Evades:
                    yield return StartCoroutine(WaitForEvades(step));
                    break;
            }
        }

        HideHint();

        if (FeedbackNotification.Instance != null && !string.IsNullOrEmpty(completeMessage)) {
            FeedbackNotification.Instance.ShowMessage(completeMessage);
        }

        if (barrier != null) {
            barrier.SetActive(false);
        }
    }

    private IEnumerator WaitForKills(LessonStep step) {
        while (AnyAlive(step.targets)) {
            yield return null;
        }
    }

    private bool AnyAlive(Enemy[] list) {
        if (list == null) {
            return false;
        }

        foreach (Enemy e in list) {
            if (e != null && e.Health > 0) {
                return true;
            }
        }

        return false;
    }

    private IEnumerator WaitForBlocks(LessonStep step) {
        blockCount = 0;
        int shown = -1;
        Block.Blocked += OnBlocked;

        while (blockCount < step.amount) {
            if (blockCount != shown) {
                shown = blockCount;
                ShowHint(step.hint + " (" + blockCount + "/" + step.amount + ")");
            }

            yield return null;
        }

        Block.Blocked -= OnBlocked;
    }

    private void OnBlocked() {
        blockCount++;
    }

    private IEnumerator WaitForEvades(LessonStep step) {
        int done = 0;
        int shown = -1;
        bool wasEvading = false;
        Evade evade = null;

        while (done < step.amount) {
            if (evade == null) {
                GameObject hero = GameObject.FindWithTag("Player");

                if (hero != null) {
                    evade = hero.GetComponent<Evade>();
                }
            }

            bool now = evade != null && evade.isEvading();

            if (now && !wasEvading) {
                done++;
            }

            wasEvading = now;

            if (done != shown) {
                shown = done;
                ShowHint(step.hint + " (" + done + "/" + step.amount + ")");
            }

            yield return null;
        }
    }

    private void ShowHint(string message) {
        if (hintText != null) {
            hintText.text = message;
            hintText.gameObject.SetActive(true);
        }
    }

    private void HideHint() {
        if (hintText != null) {
            hintText.gameObject.SetActive(false);
        }
    }
}
