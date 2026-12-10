/*  Enemy.cs
    Enemy base class.

    Reference:
    Davis, Micha L. "Modular Enemies Using Abstract Classes and Interfaces in Unity." Medium.
    https://micha-l-davis.medium.com/modular-enemies-using-abstract-classes-and-interfaces-in-unity-6fa833057ecc

    Adapted for this game project.
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public abstract class Enemy : MonoBehaviour, IDamageable
{
    public int Health { get { return health; } set { health = value; } }

    // Health, speed, loot
    [SerializeField]
    protected int health;
    [SerializeField]
    protected float speed;
    [SerializeField]
    protected int g;

    [Header("Spawn Delay")]
    [SerializeField] protected float attackStartDelay = 1.5f;
    private float spawnTime;

    [System.Serializable]
    protected class MonsterDrop {
        public Item item;
        public int quantity = 1;

        [Range(0, 100)]
        public int dropChance = 50;
    }

    [Header("Monster Drops")]
    [SerializeField] protected List<MonsterDrop> monsterDrops = new List<MonsterDrop>();

    [Header("Enemy Health Bar")]
    [SerializeField] protected Slider healthBar;

    [Header("Facing")]
    [SerializeField] protected bool facePlayer = false;
    [SerializeField] protected float faceRange = 5f;          // match the enemy's shooting range
    [SerializeField] protected bool spriteFacesRight = true;  // untick if the art faces left

    [Header("Wandering")]
    [SerializeField] protected bool wander = false;
    [SerializeField] protected float wanderRadius = 2f;      // how far from its spawn spot it roams
    [SerializeField] protected float stopDistance = 4f;      // freezes when the player is this close
    [SerializeField] protected Vector2 pauseRange = new Vector2(1f, 3f);   // idle time between moves

    private Vector3 homePos;
    private Vector3 wanderTarget;
    private bool hasWanderTarget;
    private float wanderWaitUntil;
    private bool hasWalkParam;
    protected int maxHealth;

    // Patrol waypoint variables
    [SerializeField]
    protected Transform pointA, pointB;
    protected Vector3 movementTarget;

    // Sprite and Animation component handle variables
    protected Animator anim;
    protected SpriteRenderer rend;

    protected bool isHit;
    protected float canTakeDamage;
    protected float damageCooldown = 0.5f;

    private bool isDead;

    // Handle to the player
    [SerializeField]
    protected Transform player;

    protected void Start() {
        spawnTime = Time.time;
        homePos = transform.position;
        Init();
        Debug.Log(gameObject.name + " | Health: " + health + " | Health Bar assigned: " + (healthBar != null));

        maxHealth = health;

        if (healthBar != null) {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    // Load each enemy with awareness of their components at start of program
    protected virtual void Init() {
        anim = GetComponentInChildren<Animator>();

        if (anim == null) {
            Debug.LogError(transform.name + " Animator is NULL");
        }

        rend = GetComponentInChildren<SpriteRenderer>();
        if (rend == null) {
            Debug.LogError(transform.name + " Sprite Renderer is NULL");
        }

        if (anim != null) {
            foreach (AnimatorControllerParameter p in anim.parameters) {
                if (p.name == "IsWalking") {
                    hasWalkParam = true;
                }
            }
        }
    }

    protected virtual void Update() {
        // Grace period after spawning: enemy ignores the player
        if (Time.time < spawnTime + attackStartDelay) {
            player = null;
            return;
        }

        // Find player spawned at runtime
        if (player == null) {
            GameObject p = GameObject.FindWithTag("Player");

            if (p != null) {
                player = p.transform;
            }
        }

        // Enemy will not move until player is found
        if (player == null) {
            return;
        }

        if (anim == null) {
            return;
        }

        FacePlayerIfInRange();

        if (wander) {
            Wander();
            return;
        }

        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Idle_anim") && !anim.GetBool("InCombat")) {
            return;
        }

        Move();
    }

    protected virtual void Move() {
        if (pointA == null || pointB == null || rend == null || anim == null) {
            return;
        }

        if (movementTarget == Vector3.zero) {
            movementTarget = pointA.position;
        }

        if (movementTarget == pointA.position) {
            rend.flipX = true;
        }

        else if (movementTarget == pointB.position) {
            rend.flipX = false;
        }

        if (transform.position == pointA.position) {
            anim.SetTrigger("Idle");
            movementTarget = pointB.position;
        }

        else if (transform.position == pointB.position) {
            anim.SetTrigger("Idle");
            movementTarget = pointA.position;
        }

        if (!isHit) {
            transform.position = Vector3.MoveTowards(transform.position, movementTarget, speed * Time.deltaTime);
        }

        if (Vector2.Distance(player.position, transform.position) > 2f) {
            isHit = false;
            anim.SetBool("InCombat", false);
        }
    }

    protected void FacePlayerIfInRange() {
        if (!facePlayer || rend == null || player == null) {
            return;
        }

        if (Vector2.Distance(player.position, transform.position) > faceRange) {
            return;
        }

        float dx = player.position.x - transform.position.x;

        // Ignore tiny differences so it doesn't flicker when you're directly above or below
        if (Mathf.Abs(dx) < 0.05f) {
            return;
        }

        bool playerIsLeft = dx < 0f;
        rend.flipX = spriteFacesRight ? playerIsLeft : !playerIsLeft;
    }

    protected virtual void Wander() {
        // Player is close: stand still and let the attack code take over
        if (Vector2.Distance(player.position, transform.position) <= stopDistance) {
            hasWanderTarget = false;
            SetWalking(false);
            return;
        }

        if (Time.time < wanderWaitUntil) {
            SetWalking(false);
            return;
        }

        if (!hasWanderTarget) {
            if (!PickWanderTarget()) {
                wanderWaitUntil = Time.time + 0.5f;
                return;
            }
        }

        Vector3 dir = wanderTarget - transform.position;

        if (rend != null && Mathf.Abs(dir.x) > 0.01f) {
            rend.flipX = dir.x < 0f;
        }

        transform.position = Vector3.MoveTowards(transform.position, wanderTarget, speed * Time.deltaTime);
        SetWalking(true);

        if (Vector3.Distance(transform.position, wanderTarget) < 0.05f) {
            hasWanderTarget = false;
            wanderWaitUntil = Time.time + Random.Range(pauseRange.x, pauseRange.y);
            SetWalking(false);
        }
    }

    private bool PickWanderTarget() {
        for (int i = 0; i < 8; i++) {
            Vector2 offset = Random.insideUnitCircle * wanderRadius;
            Vector3 target = homePos + new Vector3(offset.x, offset.y, 0f);

            if (Vector3.Distance(target, transform.position) < 0.5f) {
                continue;
            }

            // Skip targets behind walls or obstacles
            if (Physics.Linecast(transform.position, target, ~0, QueryTriggerInteraction.Ignore)) {
                continue;
            }

            wanderTarget = target;
            hasWanderTarget = true;
            return true;
        }

        return false;
    }

    protected void SetWalking(bool walking) {
        if (hasWalkParam && anim != null) {
            anim.SetBool("IsWalking", walking);
        }
    }

    public void Damage(int damageAmount) {
        if (isDead || damageAmount <= 0) {
            return;
        }

        if (Time.time < canTakeDamage) {
            return;
        }

        canTakeDamage = Time.time + damageCooldown;
        HitEffect.Play(gameObject);

        if (anim != null) {
            anim.SetTrigger("Hit");
        }
            
        Health = Mathf.Max(0, Health - damageAmount);
        isHit = true;

        if (anim != null) {
            anim.SetBool("InCombat", true);
        }
            
        if (healthBar != null) {
            healthBar.value = Health;
        }

        if (Health <= 0) {
            isDead = true;
            Debug.Log("Enemy defeated! Calling DropMonsterItems()");

            string drops = DropMonsterItems();

            if (Inventory.Singleton != null && g > 0) {
                Inventory.Singleton.AddGold(g);
                Debug.Log(name + " dropped " + g + " gold");
                drops += (drops.Length > 0 ? ", " : "") + g + " gold";
            }

            if (drops.Length > 0 && PickupNotification.Instance != null) {
                PickupNotification.Instance.ShowNotification("Received " + drops + "!");
            }
            
            // Midboss event upon defeat
            MidbossCombat midboss = GetComponent<MidbossCombat>();
            if (midboss != null) {
                midboss.OnDefeated();
            }

            // Final boss event upon defeat
            FinalBoss finalBoss = GetComponent<FinalBoss>();
            if (finalBoss != null) {
                finalBoss.DefeatBoss();
            }

            Destroy(gameObject, 0.5f);
        }
    }

    private string DropMonsterItems() {
        Debug.Log("DropMonsterItems called! Drop count: " + monsterDrops.Count);

        if (Inventory.Singleton == null) {
            Debug.LogError("Monster drop failed: Inventory.Singleton is null!");
            return "";
        }

        string received = "";

        foreach (MonsterDrop drop in monsterDrops) {
            Debug.Log("Checking drop: " + drop.item + " | Chance: " + drop.dropChance);

            if (drop.item == null || drop.quantity <= 0) {
                Debug.LogWarning("Monster drop skipped: Missing item or invalid quantity.");
                continue;
            }

            int roll = Random.Range(0, 100);

            Debug.Log("Drop roll for " + drop.item.name + ": " + roll + " / Chance: " + drop.dropChance);

            if (roll >= drop.dropChance) {
                Debug.Log(drop.item.name + " did not drop.");
                continue;
            }

            bool added = Inventory.Singleton.AddItem(drop.item, drop.quantity);

            Debug.Log(added
                ? drop.item.name + " successfully added to inventory!"
                : drop.item.name + " failed to add to inventory!");

            if (added) {
                string label = drop.quantity > 1 ? drop.item.name + " x" + drop.quantity : drop.item.name;
                received += (received.Length > 0 ? ", " : "") + label;
            }
        }

        return received;
    }

    // Shows or hides the enemy's health bar (used by the mimic until it wakes up)
    protected void SetHealthBarVisible(bool visible) {
        if (healthBar == null) {
            return;
        }

        Canvas barCanvas = healthBar.GetComponentInParent<Canvas>();

        if (barCanvas != null) {
            barCanvas.enabled = visible;
        }
        else {
            healthBar.gameObject.SetActive(visible);
        }
    }
    
    protected virtual void Attack() {}
}
    
