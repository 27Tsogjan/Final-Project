using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AttackEffectSlot
{
    public string label = "Attack";
    public Sprite[] frames;             // drop the sliced attack sprites here, in order
    public float frameRate = 12f;
    public float distance = 0.7f;       // how far in front of the character it appears
    public float scale = 1f;
    public bool rotateToTarget = true;
    public float rotationOffset = 0f;   // 0 if the art points right, -90 if it points up
    public int sortingOrder = 5;
}

public class AttackEffect : MonoBehaviour
{
    public AttackEffectSlot[] effects;

    private Transform player;

    // For enemies: call this from an animation event. It aims at the hero.
    public void PlayEffect(int index) {
        if (player == null) {
            GameObject p = GameObject.FindWithTag("Player");

            if (p != null) {
                player = p.transform;
            }
        }

        Vector3 direction = Vector3.right;

        if (player != null) {
            direction = player.position - transform.position;
        }

        Play(index, direction);
    }

    // For heroes: call this from the attack script with the facing direction.
    public void Play(int index, Vector3 direction) {
        if (effects == null || index < 0 || index >= effects.Length) {
            return;
        }

        AttackEffectSlot slot = effects[index];

        if (slot.frames == null || slot.frames.Length == 0) {
            return;
        }

        direction.z = 0f;

        if (direction.sqrMagnitude < 0.0001f) {
            direction = Vector3.right;
        }

        direction.Normalize();

        GameObject fx = new GameObject("AttackEffect");
        fx.transform.position = transform.position + direction * slot.distance;
        fx.transform.localScale = Vector3.one * slot.scale;

        if (slot.rotateToTarget) {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            fx.transform.rotation = Quaternion.Euler(0f, 0f, angle + slot.rotationOffset);
        }

        SpriteRenderer sr = fx.AddComponent<SpriteRenderer>();
        sr.sprite = slot.frames[0];
        sr.sortingOrder = slot.sortingOrder;

        float rate = Mathf.Max(slot.frameRate, 1f);

        // Cleans itself up even if the attacker is destroyed mid-effect
        Destroy(fx, slot.frames.Length / rate);

        StartCoroutine(Animate(sr, slot.frames, rate));
    }

    private IEnumerator Animate(SpriteRenderer sr, Sprite[] frames, float rate) {
        for (int i = 1; i < frames.Length; i++) {
            yield return new WaitForSeconds(1f / rate);

            if (sr == null) {
                yield break;
            }

            sr.sprite = frames[i];
        }
    }
}
