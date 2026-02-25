using UnityEngine;

public class Bullet_S : MonoBehaviour
{

    private const int PLAYER_BULLET_DAMAGE = 10;

    void Start()
    {

    }


    void Update()
    {

    }
    
    private void OnTriggerEnter2D(Collider2D Col)
    {
        if (Col.gameObject.CompareTag("RockTag"))
        {
            Destroy(gameObject);
        }
        if (Col.gameObject.CompareTag("Enemy1"))
        {
            // HealthHandler healthHandlerGameObject1 = Col.gameObject.GetComponent<HealthHandler>();
            // healthHandlerGameObject1.GetHealthSystem().Damage(10);

            IDamageable damageable = Col.GetComponent<IDamageable>();
            if(damageable != null)
            {
                damageable.Damageable(PLAYER_BULLET_DAMAGE);
            }
            Destroy(gameObject);
        }
        if (Col.gameObject.CompareTag("Enemy2"))
        {
            // HealthHandler healthHandlerGameObject2 = Col.gameObject.GetComponent<HealthHandler>();
            // healthHandlerGameObject2.GetHealthSystem().Damage(10);

            IDamageable damageable = Col.GetComponent<IDamageable>();
            if(damageable != null)
            {
                damageable.Damageable(PLAYER_BULLET_DAMAGE);
            }
            Destroy(gameObject);
        }
    }
}
