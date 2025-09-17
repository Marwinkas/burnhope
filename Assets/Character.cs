using UnityEngine;
using System.Collections;

public class Character : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float groundAccel = 50f;
    [SerializeField] private float airAccel = 20f;
    [SerializeField] private float friction = 10f;

    [Header("Прыжок / BunnyHop")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float bunnyhopMultiplier = 1.1f;
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("Рывок (Dash)")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float dashCooldown = 0.5f;

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundMask;

    private Rigidbody rb;
    private bool isGrounded;
    private float lastGroundedTime;
    private float lastJumpPressedTime;
    private float lastDashTime;

    private bool canDash = true;
    private bool hasAirDashed = false;
    private bool isDashing = false;
    private Vector3 dashDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    void Update()
    {
        // Проверка земли
        bool groundedNow = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        if (groundedNow)
        {
            lastGroundedTime = Time.time;
            canDash = true;
            hasAirDashed = false;
        }
        isGrounded = groundedNow;

        // Прыжок (буфер)
        if (Input.GetButtonDown("Jump"))
            lastJumpPressedTime = Time.time;

        if (Time.time - lastJumpPressedTime <= jumpBufferTime && Time.time - lastGroundedTime <= coyoteTime)
        {
            DoJump();
            lastJumpPressedTime = -999f;
        }

        // Рывок (Dash) в 8 направлениях
        if (Input.GetKeyDown(KeyCode.LeftShift) && (isGrounded || !hasAirDashed) && Time.time >= lastDashTime + dashCooldown)
        {
            Vector3 inputDir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, 0f);
            if (Input.GetKey(KeyCode.W)) inputDir.y += 1f;
            if (Input.GetKey(KeyCode.S)) inputDir.y -= 1f;

            if (inputDir == Vector3.zero)
                inputDir = new Vector3(transform.localScale.x >= 0 ? 1 : -1, 0f, 0f);

            inputDir.Normalize();
            dashDirection = inputDir;
            StartCoroutine(DashCoroutine());

            if (!isGrounded) hasAirDashed = true;
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = 0f; // для вертикальных движений при управлении во время рывка
        if (Input.GetKey(KeyCode.W)) y += 1f;
        if (Input.GetKey(KeyCode.S)) y -= 1f;

        Vector3 vel = rb.linearVelocity;

        float accel = isGrounded ? groundAccel : airAccel;

        // Управление движением добавляется поверх рывка
        if (Mathf.Abs(x) > 0.1f)
        {
            vel.x = Mathf.MoveTowards(vel.x, x * moveSpeed + (isDashing ? dashDirection.x * dashSpeed : 0f), accel * Time.fixedDeltaTime);
        }
        else if (isGrounded)
        {
            vel.x = Mathf.MoveTowards(vel.x, (isDashing ? dashDirection.x * dashSpeed : 0f), friction * Time.fixedDeltaTime);
        }

        if (isDashing)
        {
            vel.y = dashDirection.y * dashSpeed; // вертикальная составляющая рывка
        }

        rb.linearVelocity = new Vector3(vel.x, vel.y, 0f);
    }

    void DoJump()
    {
        float horizontalSpeed = Mathf.Abs(rb.linearVelocity.x);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, 0f);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        if (horizontalSpeed > 0.1f)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x * bunnyhopMultiplier, rb.linearVelocity.y, 0f);
        }
    }

    IEnumerator DashCoroutine()
    {
        isDashing = true;
        canDash = false;
        lastDashTime = Time.time;

        rb.useGravity = false;

        yield return new WaitForSeconds(dashDuration);

        rb.useGravity = true;
        isDashing = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}
