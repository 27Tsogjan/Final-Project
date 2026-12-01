/*  Projectile.cs
    Projectile behavior for ranged combat.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour {
    [Header("Projectile Settings")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifetime = 3f;

    private Rigidbody rb;
    private GameObject owner;
    private int finalDamage;
    private bool hasHit;

    void Awake() {
        rb = GetComponent<Rigidbody>();

        if (rb == null) {
            Debug.LogError("Projectile Rigidbody is missing!", gameObject);
        }
    }

    void Start() {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 direction, GameObject projectileOwner) {
        owner = projectileOwner;

        // Damage with equipment bonuses applied
        finalDamage = damage;

        if (Inventory.Singleton != null) {
            finalDamage += Inventory.Singleton.totalAttack;
        }

        direction.z = 0f;
        direction.Normalize();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

        if (rb != null) {
            rb.velocity = direction * speed;
        }
        else {
            Debug.LogError("Projectile is missing its Rigidbody!", gameObject);
        }
    }

    void OnTriggerEnter(Collider other) {
        if (hasHit) {
            return;
        }

        // Projectile will not damage owner
        if (other.gameObject == owner || other.transform.root.gameObject == owner) {
            return;
        }

        IDamageable target = other.GetComponentInParent<IDamageable>();

        if (target != null) {
            hasHit = true;
            target.Damage(finalDamage);
            Destroy(gameObject);
        }
    }
}