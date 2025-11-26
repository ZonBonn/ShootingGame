using UnityEngine;

public class FireBullet_S : MonoBehaviour
{
    public GameObject refBulletOBJ;
    public GameObject refmuzzleOBJ;
    private Transform refTransformFirePos;
    [SerializeField] float coolDownNextShoot;
    private float m_coolDownNextShoot;
    [SerializeField] float bulletForce;

    [SerializeField] private playerAnimation_S playerAnimation_S;

    void Start()
    {
        refTransformFirePos = gameObject.transform.Find("firePos").GetComponent<Transform>();
        // playerAnimation_S = gameObject.transform.parent.GetComponent<playerAnimation_S>();
    }


    void Update()
    {
        if (playerAnimation_S.DoneOnce == true)
            return;

        m_coolDownNextShoot -= Time.deltaTime;
        if (Input.GetMouseButton(0) && m_coolDownNextShoot <= 0)
        {
            fireGun();
            m_coolDownNextShoot = coolDownNextShoot;
        }
    }
    private void fireGun()
    {
        UnityEngine.Vector2 spawnBulletPos = refTransformFirePos.position;
        GameObject cloneBullet = Instantiate(refBulletOBJ, spawnBulletPos, UnityEngine.Quaternion.identity);
        GameObject clonemuzzle = Instantiate(refmuzzleOBJ, spawnBulletPos, refTransformFirePos.rotation, transform);
        cloneBullet.GetComponent<Rigidbody2D>().linearVelocity = refTransformFirePos.right * bulletForce;
        Destroy(cloneBullet, 3);
        Destroy(clonemuzzle, 0.09f);
    }

    public playerAnimation_S GetPlayerAnimation()
    {
        return playerAnimation_S;
    }

    public void SetPlayerAnimation(playerAnimation_S playerAnimation_S)
    {
        this.playerAnimation_S = playerAnimation_S;
    }
}
