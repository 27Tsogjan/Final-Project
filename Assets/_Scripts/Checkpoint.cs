using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum RoomKind { Start, Generic, Midboss, Gate, FinalBoss }

public static class Checkpoint
{
    public static bool HasCheckpoint;
    public static RoomKind kind;
    public static int genericIndex;
    public static DoorSide entrySide;
    public static int roomsVisited;
    public static int roomsNeeded;
    public static int roomsNeededAfter;
    public static bool midbossReached;
    public static int storyProgress;

    public static int gold;
    public static List<Item> itemList = new List<Item>();
    public static List<int> itemAmounts = new List<int>();
    public static List<Item> equipped = new List<Item>();

    public static void Clear() {
        HasCheckpoint = false;
        gold = 0;
        itemList.Clear();
        itemAmounts.Clear();
        equipped.Clear();
    }
}