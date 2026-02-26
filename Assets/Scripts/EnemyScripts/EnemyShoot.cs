using UnityEngine;


public class EnemyShoot : MonoBehaviour
{
    public GameObject enemyBulletGameObject;
    [SerializeField] float spawnBullet;
    private float timer;
    public GameObject player; // đã được gán hộ bên EnemySpawner.cs :)
    public float bulletSpeed;
    private Rigidbody2D rb2d;

    // check death of player and enemy
    public playerAnimation_S playerAnimation_S;
    private enemyAnimation_S enemyAnimation_S;

    private void Start()
    {
        timer = spawnBullet;
        playerAnimation_S = player.GetComponent<playerAnimation_S>();
        enemyAnimation_S = gameObject.GetComponent<enemyAnimation_S>();
    }
    private void Update()
    {
        if (playerAnimation_S.DoneOnce == true || enemyAnimation_S.getCurrentEnemyState() == EnemyState.Death)
            return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            enemyFire();
            timer = spawnBullet;
        }
    }

    private void enemyFire()
    {
        GameObject cloneEnemyBullet = Instantiate(enemyBulletGameObject, gameObject.transform.position, Quaternion.identity);
        // enemyBullet enemyBullet_S = cloneEnemyBullet.GetComponent<enemyBullet>();
        // enemyBullet_S.playerHealthHandler = player.GetComponent<HealthHandler>();
        
        rb2d = cloneEnemyBullet.GetComponent<Rigidbody2D>();
        // Vector3 direcMove = (player.transform.position - this.transform.position- new Vector3(0, 0.5f, 0)).normalized;
        Vector3 direcMoveNew = (PlayerRealPosition.Instance.GetPlayerRealPosition() - this.transform.position).normalized;
        rb2d.linearVelocity = bulletSpeed * direcMoveNew;

        Destroy(cloneEnemyBullet, 5);
    }
}
