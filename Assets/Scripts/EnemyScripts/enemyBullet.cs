using UnityEngine;

public class enemyBullet : MonoBehaviour
{
    private const int BULLET_DAMAGE = 10;

    // public HealthHandler playerHealthHandler;

    private void OnTriggerEnter2D(Collider2D Col)
    {
        if (Col.gameObject.CompareTag("RockTag"))
        {
            Destroy(gameObject);
        }
        if (Col.gameObject.CompareTag("Player"))
        {
            // playerHealthHandler.GetHealthSystem().Damage(10);

            IDamageable damageable = Col.GetComponent<IDamageable>();
            if(damageable != null)
            {
                // damageable.Damageable(BULLET_DAMAGE);
            }
            Destroy(gameObject);
        }
    }
}
