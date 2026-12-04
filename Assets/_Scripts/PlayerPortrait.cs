/*  PlayerPortrait.cs
    Displays the selected character's health portrait.
*/

using UnityEngine;

public class PlayerPortrait : MonoBehaviour
{
    [Header("Character Portraits")]
    public GameObject knightImage;
    public GameObject archerImage;

    private void Start() {
        int selectedCharacter = PlayerPrefs.GetInt("selectedCharacter", 0);

        knightImage.SetActive(selectedCharacter == 0);
        archerImage.SetActive(selectedCharacter == 1);
    }
}