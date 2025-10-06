using UnityEngine;

public class PlayerForwardMovement : MonoBehaviour
{
    public float forwardSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.3f;
    public float dashCooldown = 1f;

    private bool isDashing = false;
    private float dashTimer = 0f;
    private float cooldownTimer = 0f;
    private bool canDash = true;

    void Update()
    {
        HandleInput();
        HandleMovement();
        UpdateTimers();
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && canDash && !isDashing)
        {
            StartDash();
        }
    }

    void HandleMovement()
    {
        float currentSpeed = isDashing ? dashSpeed : forwardSpeed;
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    void StartDash()
    {
        isDashing = true;
        canDash = false;
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
    }

    void UpdateTimers()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }

        if (!canDash && !isDashing)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                canDash = true;
            }
        }
    }
}