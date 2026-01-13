using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 180f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 3f;

    [Header("Turret")]
    public Transform turret;

    Rigidbody2D rb;
    float moveInput;
    float rotateInput;
    float fireTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleMovementInput();
        HandleShootingInput();
        RotateTurret();
    }

    void FixedUpdate()
    {
        MoveHull();
    }

    // ----------------------
    // INPUT HANDLING
    // ----------------------
    void HandleMovementInput()
    {
        // Forward/backward
        moveInput = 0f;
        if (Input.GetKey(ControlManager.Instance.keys["Front"])) moveInput = 1f;
        if (Input.GetKey(ControlManager.Instance.keys["Back"])) moveInput = -1f;

        // Rotate left/right
        rotateInput = 0f;
        if (Input.GetKey(ControlManager.Instance.keys["Rotate_left"])) rotateInput = 1f;
        if (Input.GetKey(ControlManager.Instance.keys["Rotate_right"])) rotateInput = -1f;
    }

    void HandleShootingInput()
    {
        fireTimer -= Time.deltaTime;

        if (Input.GetKey(ControlManager.Instance.keys["Shoot"]) && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = 1f / fireRate;
        }
    }

    // ----------------------
    // MOVEMENT
    // ----------------------
    void MoveHull()
    {
        // Rotate hull
        float rotation = rotateInput * rotationSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + rotation);

        // Move forward/back
        Vector2 forward = transform.up;
        rb.MovePosition(rb.position + forward * moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    // ----------------------
    // SHOOTING
    // ----------------------
    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bulletObj.transform.up = firePoint.up;

        Bullet b = bulletObj.GetComponent<Bullet>();
        if (b != null)
        {
            b.damage = 1;
            b.targetTag = "Enemy";
        }
    }

    // ----------------------
    // TURRET
    // ----------------------
    void RotateTurret()
    {
        if (turret == null) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - turret.position);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        turret.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }
}