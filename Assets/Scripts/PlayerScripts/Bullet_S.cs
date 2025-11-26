using UnityEngine;

public class Bullet_S : MonoBehaviour
{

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
            HealthHandler healthHandlerGameObject1 = Col.gameObject.GetComponent<HealthHandler>();
            healthHandlerGameObject1.GetHealthSystem().Damage(10);
            Destroy(gameObject);
        }
        if (Col.gameObject.CompareTag("Enemy2"))
        {
            HealthHandler healthHandlerGameObject2 = Col.gameObject.GetComponent<HealthHandler>();
            healthHandlerGameObject2.GetHealthSystem().Damage(10);
            Destroy(gameObject);
        }
    }
}
