using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyTankRangedAI : MonoBehaviour
{
    enum State { Patrol, Chase, Attack }
    State state = State.Patrol;

    [Header("References")]
    public Transform player;
    Rigidbody2D rb;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float detectionRange = 7f;
    public float attackRange = 4f;
    Vector2 movement;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    int patrolIndex;
    public float patrolWaitTime = 1f;
    float patrolTimer;

    [Header("Attack")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireCooldown = 1.5f;
    float fireTimer;

    [Header("Turret")]
    public Transform hull;
    public Transform turret;
    bool aimTurretAtPlayer;

    [Header("Walls/LOS")]
    public LayerMask wallLayer;
    public float wallCheckDistance = 1.2f;
    public float sideCheckDistance = 2f;
    public float memoryDuration = 2f;
    float lastSeenTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        switch (state)
        {
            case State.Patrol:
                aimTurretAtPlayer = false;
                Patrol();
                if (distance <= detectionRange && HasLineOfSightToPlayer())
                {
                    state = State.Chase;
                    lastSeenTime = Time.time;
                }
                break;

            case State.Chase:
                aimTurretAtPlayer = true;
                Chase(distance);
                break;

            case State.Attack:
                aimTurretAtPlayer = true;
                Attack(distance);
                break;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
        RotateHull();
        RotateTurret();
    }

    // Patrol
    void Patrol()
    {
        if (patrolPoints.Length == 0)
        {
            movement = Vector2.zero;
            return;
        }

        Vector2 target = patrolPoints[patrolIndex].position;
        movement = (target - (Vector2)transform.position).normalized;

        if (Vector2.Distance(transform.position, target) < 0.2f)
        {
            patrolTimer += Time.deltaTime;
            movement = Vector2.zero;
            if (patrolTimer >= patrolWaitTime)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                patrolTimer = 0f;
            }
        }
    }

    // Chase
    void Chase(float distance)
    {
        if (distance > detectionRange || Time.time - lastSeenTime > memoryDuration)
        {
            state = State.Patrol;
            movement = Vector2.zero;
            return;
        }

        if (HasLineOfSightToPlayer())
            lastSeenTime = Time.time;

        if (distance <= attackRange)
        {
            state = State.Attack;
            movement = Vector2.zero;
            return;
        }

        Vector2 dir = (player.position - transform.position).normalized;
        movement = WallInFront(dir) ? ChooseSideDirection(dir) : dir;
    }

    // Attack
    void Attack(float distance)
    {
        movement = Vector2.zero;

        if (distance > attackRange)
        {
            state = State.Chase;
            return;
        }

        if (HasLineOfSightToPlayer())
        {
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireCooldown;
            }
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null || player == null)
            return;

        Vector2 direction = (player.position - firePoint.position).normalized;

        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bulletObj.transform.up = direction;

        Bullet b = bulletObj.GetComponent<Bullet>();
        if (b != null)
        {
            b.damage = 1;
            b.targetTag = "Player";
        }
    }

    void RotateHull()
    {
        if (movement == Vector2.zero || hull == null) return;
        float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg;
        hull.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    void RotateTurret()
    {
        if (turret == null) return;

        Vector2 dir = aimTurretAtPlayer && player != null ? (player.position - turret.position) : movement;
        if (dir == Vector2.zero) return;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        turret.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    bool HasLineOfSightToPlayer()
    {
        if (player == null) return false;

        Vector2 origin = firePoint.position;
        Vector2 direction = player.position - firePoint.position;
        float distance = direction.magnitude;

        RaycastHit2D hit = Physics2D.Raycast(origin, direction.normalized, distance, wallLayer);
        return hit.collider == null;
    }

    bool WallInFront(Vector2 direction)
    {
        return Physics2D.Raycast(transform.position, direction, wallCheckDistance, wallLayer);
    }

    Vector2 ChooseSideDirection(Vector2 forward)
    {
        Vector2 left = Vector2.Perpendicular(forward);
        Vector2 right = -left;

        float leftSpace = CheckSide(left);
        float rightSpace = CheckSide(right);

        return leftSpace > rightSpace ? left : right;
    }

    float CheckSide(Vector2 dir)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, sideCheckDistance, wallLayer);
        return hit.collider ? hit.distance : sideCheckDistance;
    }
}
