using System;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.LightAnchor;

public class PlayerVisuals : MonoBehaviour
{
    [SerializeField] private ParticleSystem flightParticles;
    private ParticleSystem.EmissionModule flightEmission;

    Animator animator;
    private PlayerController playerController;

    private int mouseDirection;
    private int runDirection;
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();

        playerController.OnGrounded += PlayerController_OnGrounded;
        playerController.OnMousePoisitionChange += PlayerController_OnMousePoisitionChange;
        playerController.OnVerticalMovement += PlayerController_OnVerticalMovement;
        playerController.OnHorizontalMovement += PlayerController_OnHorizontalMovement;
        SetEnableParticleSystem(false);
    }

    private void PlayerController_OnGrounded(object sender, bool isGrounded)
    {
        animator.SetBool("isGrounded", isGrounded);
    }

    private void PlayerController_OnMousePoisitionChange(object sender, int mausePosSign)
    {
        mouseDirection = mausePosSign;
        UpdateRelativeRunDirection();
    }

    private void PlayerController_OnHorizontalMovement(object sender, int moveDir)
    {
        runDirection = moveDir;
        UpdateRelativeRunDirection();

    }

    private void PlayerController_OnVerticalMovement(object sender, bool isJumping)
    {
               SetEnableParticleSystem(isJumping);
               animator.SetBool("isJumping", isJumping);
    }


    private void SetEnableParticleSystem(bool enabled)
    {

       // if (flightEmission.enabled == enabled) return;

        flightEmission = flightParticles.emission;
        flightEmission.enabled = enabled;
    }

    private void UpdateRelativeRunDirection()
    {
        // combine mouse + run into relative movement
        int relativeDirection = mouseDirection * runDirection;

        // 1 = running forward relative to aim
        // -1 = running backward relative to aim
        // 0 = idle or no direction
        animator.SetInteger("relativeRunDirection", relativeDirection);
    }


}
