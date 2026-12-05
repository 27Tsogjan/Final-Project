/*  CharacterSelection.cs
    Allows player to select the character they want to play as.

    Reference:
    RumpledCode. "Unity Tutorial - Simple Character Selection System." YouTube.
    https://www.youtube.com/watch?v=3qlRgICRoeA

    Adapted for this game project.
*/

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CharacterSelection : MonoBehaviour
{
    public GameObject[] characters;
    public int selectedCharacter = 0;
    public AudioClip characterSelectionMusic;
    public AudioClip buttonClickSFX;

    [Header("Character Info (same order as Characters)")]
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public string[] characterNames;
    [TextArea(3, 8)] public string[] characterDescriptions;

    public void Start() {
        if (SoundManager.Instance != null && characterSelectionMusic != null) {
            SoundManager.Instance.PlayMusic(characterSelectionMusic);
        }

        ShowInfo();
    }

    public void NextCharacter() {
        PlayClick();
        characters[selectedCharacter].SetActive(false);
        selectedCharacter = (selectedCharacter + 1) % characters.Length;
        characters[selectedCharacter].SetActive(true);
        ShowInfo();
    }

    public void PreviousCharacter() {
        PlayClick();
        characters[selectedCharacter].SetActive(false);
        selectedCharacter--;

        if (selectedCharacter < 0) {
            selectedCharacter += characters.Length;
        }

        characters[selectedCharacter].SetActive(true);
        ShowInfo();
    }

    public void StartGame() {
        PlayClick();
        PlayerPrefs.SetInt("selectedCharacter", selectedCharacter);
        SceneManager.LoadScene(2);
    }

    private void ShowInfo() {
        if (nameText != null && characterNames != null && selectedCharacter < characterNames.Length) {
            nameText.text = characterNames[selectedCharacter];
        }

        if (descriptionText != null && characterDescriptions != null && selectedCharacter < characterDescriptions.Length) {
            descriptionText.text = characterDescriptions[selectedCharacter];
        }
    }

    private void PlayClick() {
        if (SoundManager.Instance != null && buttonClickSFX != null) {
            SoundManager.Instance.Play(buttonClickSFX);
        }
    }
}