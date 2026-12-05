/*  RoomManager.cs
    Creates and manages room progression, randomizes rooms, and loads boss rooms.
    Positions player at the correct entry point and handles checkpoints.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    [Header("Room Prefabs")]
    public GameObject startRoom;
    public GameObject[] genericRooms;
    public GameObject midbossRoom;
    public GameObject gateRoom;
    public GameObject finalBossRoom;

    [Header("Reward Notification")]
    public RewardNotification rewardNotification;

    [Header("Generic rooms before the midboss")]
    public int minRooms = 6;
    public int maxRooms = 8;

    [Header("Generic rooms between the midboss and the gate")]
    public int minRoomsAfter = 2;
    public int maxRoomsAfter = 3;

    private GameObject currentRoom;
    private int lastIndex = -1;
    private int roomsVisited = 0;
    private int roomsNeeded;
    private int roomsNeededAfter;
    private bool midbossReached = false;
    private bool restoring = false;

    private void Awake() {
        Instance = this;
    }

    private IEnumerator Start() {
        // Wait a frame so LoadCharacters has spawned the hero
        yield return null;

        if (Checkpoint.HasCheckpoint) {
            RestoreFromCheckpoint();
        }
        else {
            roomsNeeded = Random.Range(minRooms, maxRooms + 1);
            roomsNeededAfter = Random.Range(minRoomsAfter, maxRoomsAfter + 1);
            Debug.Log("Rooms before midboss: " + roomsNeeded + ", rooms after: " + roomsNeededAfter);

            LoadRoom(RoomKind.Start, 0, DoorSide.Bottom, false);
        }
    }

    // exitedThrough = the side of the room the hero just left by
    public void NextRoom(DoorSide exitedThrough) {
        DoorSide entrySide = Room.Opposite(exitedThrough);

        if (!midbossReached) {
            if (roomsVisited >= roomsNeeded) {
                midbossReached = true;
                roomsVisited = 0;
                LoadRoom(RoomKind.Midboss, 0, entrySide, false);
                return;
            }
        }
        else if (roomsVisited >= roomsNeededAfter) {
            LoadRoom(RoomKind.Gate, 0, entrySide, false);
            return;
        }

        roomsVisited++;

        int index = Random.Range(0, genericRooms.Length);

        // Avoid the same layout twice in a row
        if (genericRooms.Length > 1) {
            while (index == lastIndex) {
                index = Random.Range(0, genericRooms.Length);
            }
        }

        lastIndex = index;

        // The first room after the midboss is a checkpoint
        bool firstAfterMidboss = midbossReached && roomsVisited == 1;
        LoadRoom(RoomKind.Generic, index, entrySide, firstAfterMidboss);
    }

    public void LoadFinalBossRoom() {
        LoadRoom(RoomKind.FinalBoss, 0, DoorSide.Left, false);
    }

    private GameObject GetPrefab(RoomKind kind, int genericIndex) {
        switch (kind) {
            case RoomKind.Start:
                return startRoom;
            case RoomKind.Generic:
                if (genericRooms == null || genericIndex < 0 || genericIndex >= genericRooms.Length) {
                    return null;
                }
                return genericRooms[genericIndex];
            case RoomKind.Midboss:
                return midbossRoom;
            case RoomKind.Gate:
                return gateRoom;
            default:
                return finalBossRoom;
        }
    }

    private void LoadRoom(RoomKind kind, int genericIndex, DoorSide entrySide, bool forceCheckpoint) {
        GameObject prefab = GetPrefab(kind, genericIndex);

        if (prefab == null) {
            Debug.LogError("RoomManager: a room prefab slot is empty.");
            return;
        }

        if (currentRoom != null) {
            Destroy(currentRoom);
        }

        currentRoom = Instantiate(prefab, Vector3.zero, Quaternion.identity);

        Room room = currentRoom.GetComponent<Room>();
        GameObject hero = GameObject.FindWithTag("Player");

        if (hero != null && room != null) {
            Transform entry = room.GetEntry(entrySide);

            if (entry != null) {
                Vector3 pos = entry.position;
                pos.z = hero.transform.position.z;
                hero.transform.position = pos;

                Rigidbody rb = hero.GetComponent<Rigidbody>();

                if (rb != null) {
                    rb.position = pos;
                    rb.velocity = Vector3.zero;
                }
            }
            else {
                Debug.LogWarning("Room has no entry point for " + entrySide);
            }
        }

        if (!restoring && room != null && (room.isCheckpoint || forceCheckpoint)) {
            SaveCheckpoint(kind, genericIndex, entrySide);
        }
    }

    private void SaveCheckpoint(RoomKind kind, int genericIndex, DoorSide entrySide) {
        Checkpoint.HasCheckpoint = true;
        Checkpoint.kind = kind;
        Checkpoint.genericIndex = genericIndex;
        Checkpoint.entrySide = entrySide;
        Checkpoint.roomsVisited = roomsVisited;
        Checkpoint.roomsNeeded = roomsNeeded;
        Checkpoint.roomsNeededAfter = roomsNeededAfter;
        Checkpoint.midbossReached = midbossReached;

        if (GameManager.Instance != null) {
            Checkpoint.storyProgress = (int)GameManager.Instance.currentProgress;
        }

        if (Inventory.Singleton != null) {
            Inventory.Singleton.SaveToCheckpoint();
        }

        if (FeedbackNotification.Instance != null) {
            FeedbackNotification.Instance.ShowMessage("Checkpoint reached!");
        }
    }

    private void RestoreFromCheckpoint() {
        restoring = true;

        roomsVisited = Checkpoint.roomsVisited;
        roomsNeeded = Checkpoint.roomsNeeded;
        roomsNeededAfter = Checkpoint.roomsNeededAfter;
        midbossReached = Checkpoint.midbossReached;

        if (Checkpoint.kind == RoomKind.Generic) {
            lastIndex = Checkpoint.genericIndex;
        }

        if (GameManager.Instance != null) {
            GameManager.Instance.currentProgress = (GameManager.StoryProgress)Checkpoint.storyProgress;
        }

        if (Inventory.Singleton != null) {
            Inventory.Singleton.LoadFromCheckpoint();
        }

        LoadRoom(Checkpoint.kind, Checkpoint.genericIndex, Checkpoint.entrySide, false);

        restoring = false;
    }
}