/*  Block.cs
    Player block mechanic.
    Reduces damage by 50%.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    // Fires every time a block reduces damage (the tutorial listens for this)
    public static event System.Action Blocked;
    [Header("Blocking")]
    [SerializeField] private KeyCode blockKey = KeyCode.R;
    [SerializeField] private float damageReduction = 0.5f;
    [Header("Shield Effect")]
    [SerializeField] private GameObject shieldPrefab;
    [SerializeField] private float shieldDistance = 0.5f;
    [SerializeField] private float shieldOffsetY = -0.25f;
    [SerializeField] private Transform shieldHitbox;

    public bool IsBlocking { get; private set; }

    private Animator anim;
    private bool hasBlockParam;
    private PlayerMovement movement;
    private GameObject shield;

    private void Start() {
        movement = GetComponent<PlayerMovement>();
        anim = GetComponentInChildren<Animator>();

        // Only drive the Animator bool if the controller has it
        if (anim != null) {
            foreach (AnimatorControllerParameter p in anim.parameters) {
                if (p.name == "IsBlocking") {
                    hasBlockParam = true;
                }
            }
        }

        if (shieldPrefab != null) {
            shield = Instantiate(shieldPrefab, transform.position, Quaternion.identity);
            shield.SetActive(false);
        }

        if (shieldHitbox != null) {
            shieldHitbox.gameObject.SetActive(false);
        }
    }

    private void Update() {
        bool wasBlocking = IsBlocking;
        IsBlocking = Input.GetKey(blockKey) && Time.timeScale > 0f;

        if (hasBlockParam) {
            anim.SetBool("IsBlocking", IsBlocking);
        }

        if (IsBlocking != wasBlocking) {
            if (shield != null) {
                shield.SetActive(IsBlocking);
            }

            if (shieldHitbox != null) {
                shieldHitbox.gameObject.SetActive(IsBlocking);
            }
        }
        HitEffect.SetReducedDamage(gameObject, IsBlocking);

    }

    private void LateUpdate() {
        if (!IsBlocking) {
            return;
        }

        Vector3 dir = movement != null ? movement.FacingDirection : Vector3.right;
        Vector3 pos = transform.position + dir * shieldDistance + Vector3.up * shieldOffsetY;

        if (shield != null) {
            shield.transform.position = pos;

            // Mirror the shield when facing left
            Vector3 s = shield.transform.localScale;
            s.x = Mathf.Abs(s.x) * (dir.x < -0.01f ? -1f : 1f);
            shield.transform.localScale = s;
        }

        if (shieldHitbox != null) {
            shieldHitbox.position = pos;
        }
    }

    private void OnDestroy() {
        if (shield != null) {
            Destroy(shield);
        }
    }

    public int ReduceDamage(int incomingDamage) {
        if (!IsBlocking) {
            return incomingDamage;
        }

        if (Blocked != null) {
            Blocked();
        }

        return Mathf.Max(1, Mathf.CeilToInt(incomingDamage * (1f - damageReduction)));
    }
}