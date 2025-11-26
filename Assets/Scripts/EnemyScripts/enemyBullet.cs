using UnityEngine;

public class enemyBullet : MonoBehaviour
{

    public HealthHandler playerHealthHandler;

    private void OnTriggerEnter2D(Collider2D Col)
    {
        if (Col.gameObject.CompareTag("RockTag"))
        {
            Destroy(gameObject);
        }
        if (Col.gameObject.CompareTag("Player"))
        {
            playerHealthHandler.GetHealthSystem().Damage(10);
            Destroy(gameObject);
        }
    }
}
