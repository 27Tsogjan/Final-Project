using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroAnimation : MonoBehaviour
{
    [SerializeField] private float walkThreshold = 0.1f;
    [SerializeField] private bool spriteFacesRight = true;   // untick if your art faces left

    private Rigidbody rb;
    private Animator anim;
    private SpriteRenderer rend;
    private PlayerMovement movement;
    private bool hasWalkParam;

    private void Start() {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
        anim = GetComponentInChildren<Animator>();
        rend = GetComponentInChildren<SpriteRenderer>();

        // Only drive the parameter if the controller has it
        if (anim != null) {
            foreach (AnimatorControllerParameter p in anim.parameters) {
                if (p.name == "IsWalking") {
                    hasWalkParam = true;
                }
            }
        }
    }

    private void Update() {
        if (anim != null && hasWalkParam && rb != null) {
            bool walking = rb.velocity.sqrMagnitude > walkThreshold * walkThreshold;
            anim.SetBool("IsWalking", walking);
        }

        if (rend != null && movement != null) {
            float x = movement.FacingDirection.x;

            if (x < -0.01f) {
                rend.flipX = spriteFacesRight;
            }
            else if (x > 0.01f) {
                rend.flipX = !spriteFacesRight;
            }
            // Moving straight up or down keeps the last facing
        }
    }
}