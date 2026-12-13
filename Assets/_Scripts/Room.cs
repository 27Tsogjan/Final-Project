/*  Room.cs
    Creates and manages room entry points, random room spawns, and spawn placement.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    [Header("Entry points (where the hero appears)")]
    [Header("Checkpoint")]
    public bool isCheckpoint;
    public Transform entryPoint;   // fallback if a side is left empty
    public Transform entryLeft;
    public Transform entryRight;
    public Transform entryTop;
    public Transform entryBottom;

    [Header("Random contents (generic rooms only)")]
    public GameObject[] possibleSpawns;
    public int minSpawns = 3;
    public int maxSpawns = 5;

    [Header("Spawn area (relative to the room, shown as a green box)")]
    public Vector2 areaCenter = Vector2.zero;
    public Vector2 areaSize = new Vector2(14f, 7f);

    [Header("Spacing")]
    public float minDistanceFromEntries = 3f;
    public float minDistanceBetweenSpawns = 1.5f;
    public float obstacleCheckSize = 0.6f;

    [Header("Room Clear Rewards")]
    public int minGoldReward = 10;
    public int maxGoldReward = 25;

    [Header("Room Clear Notification")]
    public bool disableClearNotification = false;
    public string clearNotificationMessage = "You cleared the room!";
    public string midbossNotificationMessage = "You defeated the Midboss! You got the Demon Lord Room Key.";

    [Header("Boss Room")]
    public bool lockUntilBossDefeated = false;
    public Enemy boss;
    public string lockedMessage = "The doors are sealed. Defeat the boss!";
    public string unlockedMessage = "The doors are open.";

    [Header("Music")]
    public AudioClip roomMusic;
    public bool resumeMusicWhenCleared = true;

    public bool IsLocked { get; private set; }

    [Range(0, 100)]
    public int itemRewardChance = 100;

    public Item[] possibleRewardItems;
    public int minItemQuantity = 1;
    public int maxItemQuantity = 1;

    private bool rewardGiven;

    public Transform GetEntry(DoorSide side) {
        Transform t = null;

        switch (side) {
            case DoorSide.Left: t = entryLeft; break;
            case DoorSide.Right: t = entryRight; break;
            case DoorSide.Top: t = entryTop; break;
            case DoorSide.Bottom: t = entryBottom; break;
        }

        return t != null ? t : entryPoint;
    }

    private IEnumerator Start() {
        if (possibleSpawns != null && possibleSpawns.Length > 0) {
            Physics.SyncTransforms();

            int count = Random.Range(Mathf.Min(minSpawns, maxSpawns), Mathf.Max(minSpawns, maxSpawns) + 1);

            List<Vector3> used = new List<Vector3>();

            for (int i = 0; i < count; i++) {
                Vector3 pos;

                if (!TryFindSpot(used, out pos)) {
                    continue;
                }

                GameObject prefab = possibleSpawns[Random.Range(0, possibleSpawns.Length)];

                if (prefab != null) {
                    Instantiate(prefab, pos, Quaternion.identity, transform);
                    used.Add(pos);
                }
            }
        }

        // Wait one frame so newly spawned enemies can initialize.
        yield return null;

        Enemy[] roomEnemies = GetComponentsInChildren<Enemy>(true);

        // No enemies means there is no room-clear reward.
        if (roomEnemies.Length == 0) {
            yield break;
        }

        // Wait until every enemy in this room is defeated.
        while (true) {
            bool enemiesAlive = false;

            foreach (Enemy enemy in roomEnemies) {
                if (enemy != null && enemy.Health > 0) {
                    enemiesAlive = true;
                    break;
                }
            }

            if (!enemiesAlive) {
                break;
            }

            yield return null;
        }

        // Wait for enemy to disappear
        yield return new WaitForSeconds(.5f);
        GiveRoomClearReward();
    }

    private void GiveRoomClearReward() {
        if (rewardGiven || Inventory.Singleton == null) {
            return;
        }

        rewardGiven = true;

        int gold = Random.Range(
            Mathf.Min(minGoldReward, maxGoldReward),
            Mathf.Max(minGoldReward, maxGoldReward) + 1
        );

        Inventory.Singleton.AddGold(gold);

        // Show notification unless disabled for this room.
        if (!disableClearNotification && RoomManager.Instance != null && RoomManager.Instance.rewardNotification != null) {

            RoomManager.Instance.rewardNotification.ShowNotification(gold, clearNotificationMessage);
        }

        if (possibleRewardItems == null || possibleRewardItems.Length == 0) {
            return;
        }

        if (Random.Range(0, 100) >= itemRewardChance) {
            return;
        }

        List<Item> availableItems = new List<Item>();

        foreach (Item item in possibleRewardItems) {
            if (item != null && Inventory.Singleton.CanAddItem(item)) {
                availableItems.Add(item);
            }
        }

        if (availableItems.Count == 0) {
            return;
        }

        Item reward = availableItems[Random.Range(0, availableItems.Count)];

        int quantity = Random.Range(Mathf.Min(minItemQuantity, maxItemQuantity), Mathf.Max(minItemQuantity, maxItemQuantity) + 1);

        Inventory.Singleton.AddItem(reward, quantity);
    }

    private bool TryFindSpot(List<Vector3> used, out Vector3 result) {
        for (int attempt = 0; attempt < 30; attempt++) {
            float x = Random.Range(-areaSize.x / 2f, areaSize.x / 2f) + areaCenter.x;
            float y = Random.Range(-areaSize.y / 2f, areaSize.y / 2f) + areaCenter.y;
            Vector3 pos = transform.position + new Vector3(x, y, 0f);

            if (TooCloseToEntry(pos) || TooCloseToOthers(pos, used) || HitsObstacle(pos)) {
                continue;
            }

            result = pos;
            return true;
        }

        result = Vector3.zero;
        return false;
    }

    private bool TooCloseToEntry(Vector3 pos) {
        Transform[] entries = { entryPoint, entryLeft, entryRight, entryTop, entryBottom };

        foreach (Transform e in entries) {
            if (e != null && Vector2.Distance(pos, e.position) < minDistanceFromEntries) {
                return true;
            }
        }

        return false;
    }

    private bool TooCloseToOthers(Vector3 pos, List<Vector3> used) {
        foreach (Vector3 u in used) {
            if (Vector2.Distance(pos, u) < minDistanceBetweenSpawns) {
                return true;
            }
        }

        return false;
    }

    private bool HitsObstacle(Vector3 pos) {
        Vector3 half = new Vector3(obstacleCheckSize, obstacleCheckSize, 2f);
        return Physics.CheckBox(pos, half, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected() {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + (Vector3)areaCenter, new Vector3(areaSize.x, areaSize.y, 0.1f));
    }

    public static DoorSide Opposite(DoorSide side) {
        switch (side) {
            case DoorSide.Left: return DoorSide.Right;
            case DoorSide.Right: return DoorSide.Left;
            case DoorSide.Top: return DoorSide.Bottom;
            default: return DoorSide.Top;
        }
    }

    private void Awake() {
        IsLocked = lockUntilBossDefeated && boss != null;
        PlayRoomMusic();
    }

    private void PlayRoomMusic() {
        if (SoundManager.Instance == null) {
            return;
        }

        // Rooms without their own track fall back to the normal exploration music
        AudioClip clip = roomMusic;

        if (clip == null && GameManager.Instance != null) {
            clip = GameManager.Instance.explorationMusic;
        }

        if (clip != null) {
            SoundManager.Instance.PlayMusic(clip);
        }
    }

    private void Update() {
        if (!IsLocked) {
            return;
        }

        // Still alive: stay locked
        if (boss != null && boss.Health > 0) {
            return;
        }

        IsLocked = false;

        if (FeedbackNotification.Instance != null && !string.IsNullOrEmpty(unlockedMessage)) {
            FeedbackNotification.Instance.ShowMessage(unlockedMessage);
        }

        if (resumeMusicWhenCleared && GameManager.Instance != null &&
            GameManager.Instance.explorationMusic != null && SoundManager.Instance != null) {
            SoundManager.Instance.PlayMusic(GameManager.Instance.explorationMusic);
        }
    }
}