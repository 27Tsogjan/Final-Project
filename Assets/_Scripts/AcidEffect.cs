/*  AcidEffect.cs
    Midboss acid skill.

    Reference:
    Davis, Micha L. "Creating Enemy Attack Behavior in Unity." Medium.
    https://micha-l-davis.medium.com/creating-enemy-attack-behavior-in-unity-a73d144ba8ae

    Adapted for this game project.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AcidEffect : MonoBehaviour {
    [Header("Acid Projectile")]
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float stopAfterSeconds = 0.85f; // ~Frame 10-11 at 12 FPS
    [SerializeField] private float damageInterval = 0.5f;   // How often continuous damage ticks

    private Rigidbody rb;
    private GameObject owner;
    private int damage;
    private float nextDamageTime = 0f;

    private void Awake() {
        rb = GetComponent<Rigidbody>();
        if (rb != null) {
            rb.sleepThreshold = 0f; // Keeps OnTriggerStay active after movement stops
        }
    }

    private void Start() {
        Destroy(gameObject, lifetime);
        StartCoroutine(StopAtLandingFrame());
    }

    public void Launch(Vector3 direction, int damageAmount, GameObject projectileOwner, float speed) {
        owner = projectileOwner;
        damage = damageAmount;

        direction.z = 0f;
        direction.Normalize();

        if (rb != null) {
            rb.velocity = direction * speed;
        }
    }

    private IEnumerator StopAtLandingFrame() {
        yield return new WaitForSeconds(stopAfterSeconds);

        if (rb != null) {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    private void OnTriggerStay(Collider other) {
        if (owner != null && (other.gameObject == owner || other.transform.root.gameObject == owner)) {
            return;
        }

        // Ignore trigger zones (doors, chests, hitboxes)
        if (other.isTrigger) {
            return;
        }

        IDamageable target = other.GetComponentInParent<IDamageable>();

        // Fly past other enemies
        if (target == null || target is Enemy) {
            return;
        }

        // Deal continuous damage until the clone disappears
        if (Time.time >= nextDamageTime) {
            target.Damage(damage);
            nextDamageTime = Time.time + damageInterval;
        }
    }
}