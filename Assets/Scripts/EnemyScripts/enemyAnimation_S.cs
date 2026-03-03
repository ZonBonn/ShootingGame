using UnityEngine;
using System;
using System.Linq;
using System.Numerics;

// Code vẫn chưa gọn vẫn cần tối ưu
public enum EnemyState { Null, Idle, Walk, Hit, Death, Attack, Fly }
public enum MonsterType{Sky, Ground}
public class enemyAnimation_S : MonoBehaviour
{
    private const int BITE_DAMAGE = 10;
    // state and type monster:
    private EnemyState currentEnemyState;
    public MonsterType monsterType;

    public bool isIDLE; // all private
    public bool isWalk;
    public bool isHit;
    public bool isDeath;
    public bool isAttack;
    public bool isFly;

    // IDLE
    public Sprite[] spriteArrIDLE = new Sprite[6];
    // Walk
    public Sprite[] spriteArrWalk = new Sprite[8];
    // Hit
    public Sprite[] spriteArrHit = new Sprite[3];
    // Death
    public Sprite[] spriteArrDeath = new Sprite[10];
    // Attack
    public Sprite[] spriteArrAttack = new Sprite[13];
    // Fly
    public Sprite[] spriteArrFly = new Sprite[6];

    // others
    private SpriteRenderer refSpriteRenderer;
    private actionTimer_S refActionTimer;
    private int IdxBody;
    private HealthHandler healthHandler;

    public Action<int, Sprite[]> OnFrameChange;
    public GameObject player;
    // private HealthSystem playerHealthSystem;

    [SerializeField] LayerMask playerLayerMask;
    

    private void Start()
    {
        refSpriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        refActionTimer = this.gameObject.GetComponent<actionTimer_S>();
        currentEnemyState = EnemyState.Null;

        healthHandler = gameObject.GetComponent<HealthHandler>();
        healthHandler.GetHealthSystem().OnTriggerHealthAsZero += () =>
        {
            changeEnemyStateAndAnimation(EnemyState.Death);
        };

        OnFrameChange += CreateAttackPositionAndHandlerAttack;

        // playerHealthSystem = player.GetComponent<HealthHandler>().GetHealthSystem();
    }
    
    

    // không tối ưu càng ngày càng có nhiều update chạy mỗi khi set lại animation, mỗi lần set thì nó lại sinh ra thêm Update thì ngày càng nặng
    // đéo đúng comment trên sai, nếu dùng TimerGeneric thì đúng còn actionTimer thì vẫn dùng 1 vòng Update duy nhất
    public void changeEnemyStateAndAnimation(EnemyState state) 
    {
        if (state != currentEnemyState)
        {
            currentEnemyState = state;
            changeOthersAnimationToDefault(currentEnemyState);
        }
        else
        {
            return;
        }


        if (currentEnemyState == EnemyState.Idle && isIDLE == true && monsterType == MonsterType.Ground)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.13f, true, (object sender, MyEventArgs e) => { changeIdxBody(spriteArrIDLE); });

        }
        else if (currentEnemyState == EnemyState.Walk && isWalk == true && monsterType == MonsterType.Ground)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.1f, true, (object sender, MyEventArgs e) => { changeIdxBody(spriteArrWalk); });
            // Debug.Log("Thực hiện hành động này khi IdxBody là: " + IdxBody);
        }
        else if (currentEnemyState == EnemyState.Hit && isHit == true && monsterType == MonsterType.Ground)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.1f, true, (object sender, MyEventArgs e) => { changeIdxBody(spriteArrHit); });
        }
        else if (currentEnemyState == EnemyState.Death && isDeath == true && monsterType == MonsterType.Ground)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.1f, false, (object sender, MyEventArgs e) =>
            {
                e.CountMySprite = spriteArrDeath.Count();
                e.currentIdx = getIdxBody();
                changeIdxBody(spriteArrDeath);
                // Xử lý riêng cho MyEventArgs ở đây
            });
        }
        else if (currentEnemyState == EnemyState.Attack && isAttack == true && monsterType == MonsterType.Ground)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.1f, true, (object sender, MyEventArgs e) => { changeIdxBody(spriteArrAttack); });
        }
        else if (currentEnemyState == EnemyState.Fly && isFly == true && monsterType == MonsterType.Sky)
        {
            refActionTimer.clearTimerDatas();
            refActionTimer.SetTimer(0.1f, true, (object sender, MyEventArgs e) => { changeIdxBody(spriteArrFly); });
        }

    }

    private void changeOthersAnimationToDefault(EnemyState state)
    {
        if (state == EnemyState.Idle)
        {
            isAttack = isDeath = isHit = isWalk = false;
            IdxBody = 0;
            isIDLE = true;
        }
        else if (state == EnemyState.Walk)
        {
            isAttack = isDeath = isHit = isIDLE = false;
            IdxBody = 0;
            isWalk = true;
        }
        else if (state == EnemyState.Hit)
        {
            isAttack = isDeath = isIDLE = isWalk = false;
            IdxBody = 0;
            isHit = true;
        }
        else if (state == EnemyState.Death)
        {
            isAttack = isHit = isIDLE = isWalk = isFly = false;
            IdxBody = 0;
            isDeath = true;
        }
        else if (state == EnemyState.Attack)
        {
            isDeath = isHit = isIDLE = isWalk = false;
            IdxBody = 0;
            isAttack = true;
        }
        else if (state == EnemyState.Fly)
        {
            isDeath = false;
            IdxBody = 0;
            isFly = true;
        }
    }

    // hàm này có thể thay thế cho tất cả các hàm changeIdxBodyXXX() bằng cách bọc hàm này trong hàm lambda để cho trùng với delegate Action
    private void changeIdxBody(Sprite[] spriteArr)
    {
        refSpriteRenderer.sprite = spriteArr[IdxBody];

        OnFrameChange.Invoke(IdxBody, spriteArr);

        ++IdxBody; // invoke create attack position in here --> in here <-- (if(Idxbody == mot frame nao do quyet dinh tao attack position))
        if (IdxBody == spriteArr.Count())
        {
            IdxBody = 0;
            if (spriteArr == spriteArrDeath)
            {
                IdxBody = spriteArrDeath.Count() - 1;
                Destroy(gameObject);
            }              
        }
    }

    public SpriteRenderer GetSpriteRenderer()
    {
        return refSpriteRenderer;
    }

    public EnemyState getCurrentEnemyState()
    {
        return currentEnemyState;
    }

    public int getIdxBody()
    {
        return IdxBody;
    }
    
    private void CreateAttackPositionAndHandlerAttack(int IdxBody, Sprite[] currentSprite)
    {
        if(IdxBody == 11 && currentSprite == spriteArrAttack)
        {
            UnityEngine.Vector3 playerPosition = PlayerRealPosition.Instance.GetPlayerRealPosition();
            UnityEngine.Vector3 enemyPosition = gameObject.transform.position;
            float enemyRealPositionYOffset = 0.4f; // trừ đi cho đúng tâm enemy
            enemyPosition.y -= enemyRealPositionYOffset;

            // Debug.Log("playerPosition" + playerPosition + "  enemyPosition" + enemyPosition);

            UnityEngine.Vector3 AttackDir = (playerPosition - enemyPosition).normalized;
            float AttackableDistance = 1.5f;
            UnityEngine.Vector3 AttackPosition = enemyPosition + AttackDir * AttackableDistance;
            // Debug.Log(AttackPosition);

            bool inRange = UnityEngine.Vector3.Distance(enemyPosition, AttackPosition) >= UnityEngine.Vector3.Distance(enemyPosition, playerPosition);
            bool inVision;
            float AngleVisualEnemy = Mathf.Atan2((playerPosition-enemyPosition).y, (playerPosition-enemyPosition).x) * Mathf.Rad2Deg;

            if (refSpriteRenderer.flipX == false)
            {
                inVision = -89 <= AngleVisualEnemy && AngleVisualEnemy <= 89;
            }
            else // flipX == true
            {
                inVision = (-180 <= AngleVisualEnemy && AngleVisualEnemy <= -90) || (90 <= AngleVisualEnemy && AngleVisualEnemy <= 180);
            }
            // Debug.Log("inRange" + inRange + " inVision" + inVision);
            // Debug.Log("AngleVisualEnemy" + AngleVisualEnemy);
            // Debug.DrawLine(enemyPosition, playerPosition, Color.green, 5f);

            if (inRange == true && inVision == true)
            {
                // Debug.Log("Bên trong if (inRange == true && inVision == true) rồi");
                RaycastHit2D raycastHit2D = Physics2D.Raycast(enemyPosition, AttackDir, UnityEngine.Vector3.Distance(enemyPosition, AttackPosition), playerLayerMask);
                Debug.DrawLine(enemyPosition, AttackPosition, Color.red, 5f);
                if(raycastHit2D.collider != null)
                {
                    GameObject GOHited = raycastHit2D.collider.gameObject;
                    if (GOHited != null)
                    {
                        IDamageable damageable = GOHited.GetComponent<IDamageable>();
                        if(damageable != null)
                        {
                            // Debug.Log("Bited Player:" + BITE_DAMAGE);
                            damageable.Damageable(BITE_DAMAGE);
                        }
                    }
                }
                else
                {
                    // Debug.Log("raycastHit2D.collider == null");
                }
                // playerHealthSystem.Damage(20);
            }
            // Debug.Log("inRange=" + inRange + " inVision=" + inVision);
        }
    }
}