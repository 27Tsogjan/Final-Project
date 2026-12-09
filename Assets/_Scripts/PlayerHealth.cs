/*  PlayerHealth.cs
    System that manages player health.
    If HP = 0, game over.

    Reference:
    Davis, Micha L. "Modular Enemies Using Abstract Classes and Interfaces in Unity." Medium.
    https://micha-l-davis.medium.com/modular-enemies-using-abstract-classes-and-interfaces-in-unity-6fa833057ecc

    Adapted for this game project.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Player Health")]
    [SerializeField] private int health = 10;
    [SerializeField] private float damageCooldown = 0.5f;

    [SerializeField] private Slider healthBar;
    [SerializeField] private int maxHealth = 10;

    private Animator anim;
    private bool hasHitParam;
    private int baseMaxHealth;
    private float canTakeDamage;
    private Coroutine regenRoutine;

    public int Health { get { return health; } set { health = value; } }

    // Health bar
    private void Start() {
        anim = GetComponentInChildren<Animator>();

        if (anim != null) {
            foreach (AnimatorControllerParameter p in anim.parameters) {
                if (p.name == "Hit") {
                    hasHitParam = true;
                }
            }
        }

        if (healthBar == null) {
            GameObject barObject = GameObject.Find("PlayerHealthBar");
            if (barObject != null) {
                healthBar = barObject.GetComponent<Slider>();
            }
        }
        
        baseMaxHealth = maxHealth;

        // Character has no equipment with health bonus at start of game
        int healthBonus = 0;

        if (Inventory.Singleton != null) {
            healthBonus = Inventory.Singleton.totalHealth;
        }

        maxHealth = baseMaxHealth + healthBonus;
        health = maxHealth;
        UpdateHealthBar();
    }

    public void UpdateEquipmentBonuses(int healthBonus) {
        // Add HP bonus
        int previousMaxHealth = maxHealth;
        maxHealth = baseMaxHealth + healthBonus;
        health += maxHealth - previousMaxHealth;
        health = Mathf.Clamp(health, 0, maxHealth);
        UpdateHealthBar();

        if (health == 0) {
            Die();
        }
    }

    public void Damage(int damageAmount) {
        if (damageAmount <= 0) {
            return;
        }
        Evade evade = GetComponent<Evade>();

        if (evade != null && evade.isEvading()) {
            return;
        }

        if (Time.time <= canTakeDamage || health <= 0) {
            return;
        }

        int finalDamage = damageAmount;
        Block block = GetComponent<Block>();
        if (block != null) {
            finalDamage = block.ReduceDamage(finalDamage);
        }

        finalDamage = Mathf.Max(1, finalDamage);

        canTakeDamage = Time.time + damageCooldown;
        Health = Mathf.Max(0, Health - finalDamage);
        HitEffect.Play(gameObject);

        if (hasHitParam && Health > 0) {
            anim.SetTrigger("Hit");
        }

        UpdateHealthBar();

        Debug.Log("Player Health: " + Health);
        Debug.Log("Damage received: " + finalDamage);

        if (health <= 0) {
            Die();
        }
    }

    private void UpdateHealthBar() {
        if (healthBar != null) {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    public bool RestoreHealth(int amount) {
        if (amount <= 0 || health <= 0 || health >= maxHealth) {
            return false;
        }

        health = Mathf.Min(health + amount, maxHealth);
        UpdateHealthBar();

        Debug.Log("Potion used! Player Health: " + Health);
        return true;
    }

    public bool StartRegen(int amountPerTick, float interval, float duration) {
        if (amountPerTick <= 0 || interval <= 0f || duration <= 0f || health <= 0 || health >= maxHealth) {
            return false;
        }

        // Drinking another one restarts the timer instead of stacking
        if (regenRoutine != null) {
            StopCoroutine(regenRoutine);
        }

        regenRoutine = StartCoroutine(RegenRoutine(amountPerTick, interval, duration));
        Debug.Log("Regen started: +" + amountPerTick + " every " + interval + "s for " + duration + "s");
        return true;
    }

    private IEnumerator RegenRoutine(int amountPerTick, float interval, float duration) {
        float elapsed = 0f;

        while (elapsed < duration) {
            yield return new WaitForSeconds(interval);
            elapsed += interval;

            if (health <= 0) {
                break;
            }

            health = Mathf.Min(health + amountPerTick, maxHealth);
            UpdateHealthBar();
        }

        regenRoutine = null;
    }

    private void Die() {
        Debug.Log("Player defeated!");

        if (GameManager.Instance != null) {
            GameManager.Instance.GameOver();
        }
    }
}