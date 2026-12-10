/*  LoadCharacters.cs
    Allows player to select the character they want to play as.

    Reference:
    RumpledCode. "Unity Tutorial - Simple Character Selection System." YouTube.
    https://www.youtube.com/watch?v=3qlRgICRoeA

    Adapted for this game project.
*/
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class LoadCharacters : MonoBehaviour
{
    public GameObject[] characterPrefabs;
    public Transform spawnPoint;
    public TMP_Text label;

    // For character portrait next to player health bar
    [SerializeField] private GameObject knightPortrait;
    [SerializeField] private GameObject archerPortrait;

    void Start() {
        int selectedCharacter = PlayerPrefs.GetInt("selectedCharacter", 0);
        Inventory.SetCharacter(selectedCharacter);

        Debug.Log("Selected character index: " + selectedCharacter);
        Debug.Log("Selected prefab: " + characterPrefabs[selectedCharacter].name);
        if (knightPortrait != null) {
            knightPortrait.SetActive(selectedCharacter == 0);
        }
        if (archerPortrait != null) {
            archerPortrait.SetActive(selectedCharacter == 1);
        }


        Debug.Log("Knight portrait: " + knightPortrait.name + " active=" + knightPortrait.activeSelf, knightPortrait);
        Debug.Log("Archer portrait: " + archerPortrait.name + " active=" + archerPortrait.activeSelf, archerPortrait);

        GameObject prefab = characterPrefabs[selectedCharacter];
        GameObject clone = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        clone.SetActive(true);
        Debug.Log("Archer spawned at: " + clone.transform.position);
        Debug.Log("Archer active: " + clone.activeInHierarchy);
        
        if (label != null) {
            label.text = prefab.name;
        }
        
        FollowCam cam = FindObjectOfType<FollowCam>();
        if (cam != null) {
            cam.player = clone;
        }

        EquipmentPoints points = clone.GetComponent<EquipmentPoints>();

        if (points != null && Inventory.Singleton != null) {
            Inventory.Singleton.headEquipmentPoint = points.headEquipmentPoint;
            Inventory.Singleton.chestEquipmentPoint = points.chestEquipmentPoint;
            Inventory.Singleton.shieldEquipmentPoint = points.shieldEquipmentPoint;
            Inventory.Singleton.weaponEquipmentPoint = points.weaponEquipmentPoint;
        }
        
        PlayerInteraction pi = clone.GetComponent<PlayerInteraction>();
        if (pi != null) {
            pi.interactionPrompt = FindObjectOfType<InteractionPrompt>();
        }
    }
}