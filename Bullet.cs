using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 1;
    public string targetTag;       // "Player" or "Enemy"
    public float lifetime = 5f;    // auto-destroy after X seconds

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (string.IsNullOrEmpty(targetTag))
        {
            Debug.LogError("Bullet targetTag is not set!");
            Destroy(gameObject);
            return;
        }

        // Hit intended target
        if (other.CompareTag(targetTag))
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(damage);

            Destroy(gameObject);
        }
        // Hit walls/environment
        else if (other.CompareTag("Environment"))
        {
            Destroy(gameObject);
        }
    }
}
