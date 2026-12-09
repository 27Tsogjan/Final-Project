using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EffectAim { AtPlayer, Facing, None }

[System.Serializable]
public class EffectSlot
{
    public string label = "Attack 1";
    public GameObject prefab;
    public EffectAim aim = EffectAim.AtPlayer;
    public float yOffset = 0f;
    public float distance = 0.7f;
    public float rotationOffset = 0f;   // 0 if the art points right, -90 if it points up
    public float scale = 1f;
    public float lifetime = 0.5f;       // set to the length of the effect animation
}

public class EnemyAttackEffect : MonoBehaviour
{
    public EffectSlot[] effects;

    private Transform player;
    private PlayerMovement movement;

    private void Start() {
        movement = GetComponentInParent<PlayerMovement>();
    }

    // Call this from an animation event, with the slot number in the Int field
    public void SpawnEffect(int index) {
        if (effects == null || index < 0 || index >= effects.Length) {
            return;
        }

        EffectSlot slot = effects[index];

        if (slot.prefab == null) {
            return;
        }

        Vector3 pos = transform.position;
        Quaternion rot = Quaternion.identity;
        bool flip = false;

        if (slot.aim != EffectAim.None) {
            Vector3 dir = GetDirection(slot.aim);
            pos += dir * slot.distance;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            rot = Quaternion.Euler(0f, 0f, angle + slot.rotationOffset);

            flip = dir.x < -0.01f;
        }

        pos.y += slot.yOffset;
        pos.z = transform.position.z;

        GameObject fx = Instantiate(slot.prefab, pos, rot);
        Vector3 s = fx.transform.localScale * slot.scale;

        // Mirror the effect when facing left, so it stays right way up
        if (flip) {
            bool artPointsUp = Mathf.Abs(Mathf.Abs(slot.rotationOffset) - 90f) < 1f;

            if (artPointsUp) {
                s.x = -s.x;
            }
            else {
                s.y = -s.y;
            }
        }

        fx.transform.localScale = s;
        Destroy(fx, slot.lifetime);
    }

    private Vector3 GetDirection(EffectAim aim) {
        Vector3 dir = Vector3.right;

        if (aim == EffectAim.Facing && movement != null) {
            dir = movement.FacingDirection;
        }
        else if (aim == EffectAim.AtPlayer) {
            if (player == null) {
                GameObject p = GameObject.FindWithTag("Player");

                if (p != null) {
                    player = p.transform;
                }
            }

            if (player != null) {
                dir = player.position - transform.position;
            }
        }

        dir.z = 0f;

        if (dir.sqrMagnitude < 0.0001f) {
            dir = Vector3.right;
        }

        return dir.normalized;
    }
}