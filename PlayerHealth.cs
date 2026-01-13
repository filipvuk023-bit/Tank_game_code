using UnityEngine;

public class PlayerHealth : Health
{
    protected override void Die()
    {
        // Call LevelManager to show death panel
        LevelManager.instance.GameOver();

        // Destroy player
        Destroy(gameObject);
    }
}
