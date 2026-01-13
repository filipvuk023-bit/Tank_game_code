using UnityEngine;

public class EnemyHealth : Health
{
    protected override void Die()
    {

        EnemyManager.instance.EnemyKilled(gameObject);

        // Prevent extra hits before destroy
        Collider2D col = GetComponent<Collider2D>();
        if (col) col.enabled = false;

        Destroy(gameObject);
    }
}
