/*  PauseMenu.cs
    Creates a pause menu.
*/

using UnityEngine.SceneManagement;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public AudioClip buttonClickSFX;

    [SerializeField] private InventoryToggle inventoryToggle;

    public bool IsPauseMenuOpen {
        get {
            return pauseMenu != null && pauseMenu.activeSelf;
        }
    }

    private void Update() {
        if (!Input.GetKeyDown(KeyCode.Escape) || pauseMenu == null) {
            return;
        }

        // No pausing once the game is over
        if (GameManager.Instance != null && GameManager.Instance.GameIsOver) {
            return;
        }

        // Don't allow pausing while the shop or inventory is open
        if (InventoryToggle.IsOpen || ShopMenu.IsOpen) {
            return;
        }


        if (pauseMenu.activeSelf) {
            Continue();
        }
        else {
            Pause();
        }
    }

    private void PlayButtonSound() {
        if (SoundManager.Instance != null && buttonClickSFX != null) {
            SoundManager.Instance.Play(buttonClickSFX);
        }
    }

    public void Pause() {
        PlayButtonSound();

        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continue() {
        PlayButtonSound();

        pauseMenu.SetActive(false);

        if (inventoryToggle != null && inventoryToggle.IsInventoryOpen) {
            Time.timeScale = 0f;
        }
        else {
            Time.timeScale = 1f;
        }
    }

    public void LoadRestart() {
        SceneManager.LoadScene(2);
    }

    public void Restart() {
        PlayButtonSound();

        Time.timeScale = 1f;
        Invoke("LoadRestart", 0.5f);
    }

    public void LoadMainMenu() {
        SceneManager.LoadScene(0);
    }

    public void MainMenu() {
        PlayButtonSound();

        Time.timeScale = 1f;
        Invoke("LoadMainMenu", 0.5f);
    }
}
