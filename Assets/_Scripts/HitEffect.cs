using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    public Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    public float duration = 0.15f;

    private SpriteRenderer[] renderers;
    private Color[] originals;
    private Coroutine running;

    // Call this from anywhere. It adds the component if the object doesn't have one yet.
    public static void Play(GameObject target) {
        HitEffect effect = target.GetComponent<HitEffect>();

        if (effect == null) {
            effect = target.AddComponent<HitEffect>();
        }

        effect.Flash();
    }

    public void Flash() {
        if (!gameObject.activeInHierarchy) {
            return;
        }

        // Hit again mid-flash: put the real colors back first
        if (running != null) {
            StopCoroutine(running);
            Restore();
        }

        renderers = GetComponentsInChildren<SpriteRenderer>();
        originals = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++) {
            originals[i] = renderers[i].color;
            renderers[i].color = flashColor;
        }

        running = StartCoroutine(Revert());
    }

    private IEnumerator Revert() {
        yield return new WaitForSeconds(duration);
        Restore();
        running = null;
    }

    private void Restore() {
        if (renderers == null) {
            return;
        }

        for (int i = 0; i < renderers.Length; i++) {
            if (renderers[i] != null) {
                renderers[i].color = originals[i];
            }
        }
    }
}
