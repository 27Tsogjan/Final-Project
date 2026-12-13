/*  RewardNotification.cs
    Reward prompt after clearing a room.
*/

using UnityEngine;
using UnityEngine.UI;

public class RewardNotification : MonoBehaviour
{
    [Header("Notification UI")]
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private Text messageText;
    [SerializeField] private Button okayButton;

    private float previousTimeScale = 1f;

    private void Awake() {
        promptPanel.SetActive(false);
        okayButton.onClick.AddListener(CloseNotification);
    }

    public void ShowNotification(int goldEarned, string message) {
        previousTimeScale = Time.timeScale;
        messageText.text = message + "\n You earned " + goldEarned + "G.";
        promptPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseNotification() {
        promptPanel.SetActive(false);
        Time.timeScale = previousTimeScale;
    }
}