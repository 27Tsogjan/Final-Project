using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    public Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    public Color frozenTint = new Color(0.45f, 0.75f, 1f, 1f);
    public Color reducedDamageTint = new Color(0.9f, 0.35f, 1f, 1f);
    public float duration = 0.15f;

    private Dictionary<SpriteRenderer, Color> originals = new Dictionary<SpriteRenderer, Color>();
    private bool flashing;
    private bool frozen;
    private bool reducedDamage;
    private Coroutine running;

    private static HitEffect Get(GameObject target) {
        HitEffect effect = target.GetComponent<HitEffect>();

        if (effect == null) {
            effect = target.AddComponent<HitEffect>();
        }

        return effect;
    }

    // Red flash when hit
    public static void Play(GameObject target) {
        Get(target).Flash();
    }

    // Blue tint while frozen
    public static void SetFrozen(GameObject target, bool on) {
        Get(target).ApplyFrozen(on);
    }

    public static void SetReducedDamage(GameObject target, bool on) {
        Get(target).ApplyReducedDamage(on);
    }

    public void Flash() {
        if (!gameObject.activeInHierarchy) {
            return;
        }

        Capture();
        flashing = true;
        Apply();

        if (running != null) {
            StopCoroutine(running);
        }

        running = StartCoroutine(Revert());
    }

    public void ApplyFrozen(bool on) {
        Capture();
        frozen = on;
        Apply();
    }

    public void ApplyReducedDamage(bool on) {
        Capture();
        reducedDamage = on;
        Apply();
    }

    private IEnumerator Revert() {
        yield return new WaitForSeconds(duration);
        flashing = false;
        Apply();
        running = null;
    }

    private void OnDisable() {
        flashing = false;
        running = null;
    }

    // Remembers each sprite's natural color (also picks up newly equipped gear)
    private void Capture() {
        List<SpriteRenderer> dead = new List<SpriteRenderer>();

        foreach (SpriteRenderer key in originals.Keys) {
            if (key == null) {
                dead.Add(key);
            }
        }

        foreach (SpriteRenderer key in dead) {
            originals.Remove(key);
        }

        foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>()) {
            if (!originals.ContainsKey(r)) {
                originals[r] = r.color;
            }
        }
    }

    private void Apply() {
        foreach (KeyValuePair<SpriteRenderer, Color> pair in originals) {
            if (pair.Key == null) {
                continue;
            }

            Color c = pair.Value;

            if (flashing) {
                c = flashColor;
            }
            else if (frozen) {
                c = new Color(c.r * frozenTint.r, c.g * frozenTint.g, c.b * frozenTint.b, c.a);
            }
            else if (reducedDamage) {
                c = new Color(c.r * reducedDamageTint.r, c.g * reducedDamageTint.g, c.b * reducedDamageTint.b, c.a);
            }

            pair.Key.color = c;
        }
    }
}