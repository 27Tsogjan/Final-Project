using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackEffect : MonoBehaviour
{
    [Header("Effect prefabs (slot 0 = first attack, slot 1 = second attack...)")]
    public GameObject[] effects;

    [Header("Settings")]
    public float lifetime = 0.5f;          // set to the length of your effect animation
    public float distance = 0.7f;          // how far from the enemy it appears
    public bool aimAtPlayer = true;
    public float rotationOffset = 0f;      // 0 if the art points right, -90 if it points up

    private Transform player;

    // Call this from an animation event on the enemy's attack clip
    public void SpawnEffect(int index) {
        if (effects == null || index < 0 || index >= effects.Length || effects[index] == null) {
            return;
        }

        if (player == null) {
            GameObject p = GameObject.FindWithTag("Player");

            if (p != null) {
                player = p.transform;
            }
        }

        Vector3 direction = Vector3.right;

        if (aimAtPlayer && player != null) {
            direction = player.position - transform.position;
        }

        direction.z = 0f;

        if (direction.sqrMagnitude < 0.0001f) {
            direction = Vector3.right;
        }

        direction.Normalize();

        Vector3 pos = transform.position + direction * distance;
        pos.z = transform.position.z;

        Quaternion rot = Quaternion.identity;

        if (aimAtPlayer) {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rot = Quaternion.Euler(0f, 0f, angle + rotationOffset);
        }

        GameObject fx = Instantiate(effects[index], pos, rot);
        Destroy(fx, lifetime);
    }
}
