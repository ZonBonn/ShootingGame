using System;
using System.Threading;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject EnemyContainer;

    [SerializeField] private GameObject enemyPF1;
    [SerializeField] private GameObject enemyPF2;
    [SerializeField] private GameObject enemyPF3;
    [SerializeField] private GameObject enemyPF4;

    [SerializeField] private GameObject player;
    [SerializeField] private FindPlayer_S findPlayer;
    [SerializeField] private GridMap gridMap;

    public Camera uiCamera;

    [SerializeField] private actionTimer_S actionTimer_S;

    [SerializeField] private int MaxEnemy1Amount = 4;
    private static int Enemy1CurrentAmount = 0;
    [SerializeField] private int MaxEnemy2Amount = 2;
    private static int Enemy2CurrentAmount;
    [SerializeField] private int MaxEnemy3Amount = 2;
    private static int Enemy3CurrentAmount;
    [SerializeField] private int MaxEnemy4Amount = 4;
    private static int Enemy4CurrentAmount;

    public float coolDownSpawnEnemy1 = 0;
    public float coolDownSpawnEnemy2 = 0;

    private void Awake()
    {
        Enemy1CurrentAmount = 0; Enemy2CurrentAmount = 0; Enemy3CurrentAmount = 0; Enemy4CurrentAmount = 0;
    }

    private void Start()
    {
        actionTimer_S = gameObject.GetComponent<actionTimer_S>();

        actionTimer_S.SetTimer(2f, true, (object sender, MyEventArgs e) =>
        {
            if (Enemy1CurrentAmount < MaxEnemy1Amount)
            {
                GameObject enemy1GameObject = Instantiate(enemyPF1, SpawnEnemyPosition(new Vector3(-12, 4, 0)), Quaternion.identity);
                enemy1GameObject.transform.SetParent(EnemyContainer.transform, false);

                movementPathFindingCharacterHandler movementPathFindingCharacterHandlerEnemy1GameObject = enemy1GameObject.GetComponent<movementPathFindingCharacterHandler>();
                movementPathFindingCharacterHandlerEnemy1GameObject.findPlayer = findPlayer;
                movementPathFindingCharacterHandlerEnemy1GameObject.gridMap = gridMap;
                enemyAnimation_S enemyAnimationEnemy1GameObject = enemy1GameObject.GetComponent<enemyAnimation_S>();
                enemyAnimationEnemy1GameObject.player = player;

                HealthSystem healthSystem = enemy1GameObject.GetComponent<HealthHandler>().GetHealthSystem();

                Action onDeath = null;
                onDeath = () =>
                {
                    DecreaseEnemy1Amount(healthSystem, onDeath); // truyền lại chính hàm đăng ký để hủy chính cái hàm đăng ký đó
                };
                healthSystem.OnTriggerHealthAsZero += onDeath;

                ++Enemy1CurrentAmount;
            }
        });
        
        actionTimer_S.SetTimer(2f, true, (object sender, MyEventArgs e) =>
        {
            if (Enemy4CurrentAmount < MaxEnemy4Amount)
            {
                GameObject enemy4GameObject = Instantiate(enemyPF4, SpawnEnemyPosition(new Vector3(-12, 4, 0)), Quaternion.identity);
                enemy4GameObject.transform.SetParent(EnemyContainer.transform, false);

                movementPathFindingCharacterHandler movementPathFindingCharacterHandlerEnemy4GameObject = enemy4GameObject.GetComponent<movementPathFindingCharacterHandler>();
                movementPathFindingCharacterHandlerEnemy4GameObject.findPlayer = findPlayer;
                movementPathFindingCharacterHandlerEnemy4GameObject.gridMap = gridMap;
                enemyAnimation_S enemyAnimationEnemy4GameObject = enemy4GameObject.GetComponent<enemyAnimation_S>();
                enemyAnimationEnemy4GameObject.player = player;

                HealthSystem healthSystem = enemy4GameObject.GetComponent<HealthHandler>().GetHealthSystem();

                Action onDeath = null;
                onDeath = () =>
                {
                    DecreaseEnemy4Amount(healthSystem, onDeath); // truyền lại chính hàm đăng ký để hủy chính cái hàm đăng ký đó
                };
                healthSystem.OnTriggerHealthAsZero += onDeath;
                
                ++Enemy4CurrentAmount;
            }
        });

        actionTimer_S.SetTimer(2f, true, (object sender, MyEventArgs e) =>
        {
            if (Enemy2CurrentAmount < MaxEnemy2Amount)
            {
                GameObject enemy2GameObject = Instantiate(enemyPF2, SpawnEnemyPosition(new Vector3(-12, 4, 0)), Quaternion.identity);
                enemy2GameObject.transform.SetParent(EnemyContainer.transform, false);

                movementPathFindingCharacterHandler movementPathFindingCharacterHandlerEnemy2GameObject = enemy2GameObject.GetComponent<movementPathFindingCharacterHandler>();
                movementPathFindingCharacterHandlerEnemy2GameObject.findPlayer = findPlayer;
                movementPathFindingCharacterHandlerEnemy2GameObject.gridMap = gridMap;
                EnemyShoot enemyShoot = enemy2GameObject.GetComponent<EnemyShoot>();
                enemyShoot.player = player;

                enemyAnimation_S enemyAnimationEnemy2GameObject = enemy2GameObject.GetComponent<enemyAnimation_S>();
                enemyAnimationEnemy2GameObject.player = player;

                HealthSystem healthSystem = enemy2GameObject.GetComponent<HealthHandler>().GetHealthSystem();

                Action onDeath = null;
                onDeath += () =>
                {
                    DecreaseEnemy2Amount(healthSystem, onDeath);
                };
                healthSystem.OnTriggerHealthAsZero += onDeath;

                ++Enemy2CurrentAmount;
            }
        });

        actionTimer_S.SetTimer(2f, true, (object sender, MyEventArgs e) =>
        {           
            if (Enemy3CurrentAmount < MaxEnemy3Amount)
            {
                GameObject enemy3GameObject = Instantiate(enemyPF3, SpawnEnemyPosition(new Vector3(-12, 4, 0)), Quaternion.identity);
                enemy3GameObject.transform.SetParent(EnemyContainer.transform, false);

                movementPathFindingCharacterHandler movementPathFindingCharacterHandlerEnemy3GameObject = enemy3GameObject.GetComponent<movementPathFindingCharacterHandler>();
                movementPathFindingCharacterHandlerEnemy3GameObject.findPlayer = findPlayer;
                movementPathFindingCharacterHandlerEnemy3GameObject.gridMap = gridMap;
                EnemyShoot enemyShoot = enemy3GameObject.GetComponent<EnemyShoot>();
                enemyShoot.player = player;

                enemyAnimation_S enemyAnimationEnemy3GameObject = enemy3GameObject.GetComponent<enemyAnimation_S>();
                enemyAnimationEnemy3GameObject.player = player;

                HealthSystem healthSystem = enemy3GameObject.GetComponent<HealthHandler>().GetHealthSystem();

                Action onDeath = null;
                onDeath += () =>
                {
                    DecreaseEnemy3Amount(healthSystem, onDeath);
                };
                healthSystem.OnTriggerHealthAsZero += onDeath;

                ++Enemy3CurrentAmount;
            }
        });

    }

    private void Update()
    {
        
    }

    private void SpawnEnemy1()
    {
        GameObject enemy1GameObject = Instantiate(enemyPF1, SpawnEnemyPosition(new Vector3(-12, 4, 0)), Quaternion.identity);
        enemy1GameObject.transform.SetParent(EnemyContainer.transform, false);

        movementPathFindingCharacterHandler movementPathFindingCharacterHandlerEnemy1GameObject = enemy1GameObject.GetComponent<movementPathFindingCharacterHandler>();
        movementPathFindingCharacterHandlerEnemy1GameObject.findPlayer = findPlayer;
        movementPathFindingCharacterHandlerEnemy1GameObject.gridMap = gridMap;

        ++Enemy1CurrentAmount;
    }

    public int getEnemy1Amount()
    {
        return Enemy1CurrentAmount;
    }

    public int getEnemy2Amount()
    {
        return Enemy2CurrentAmount;
    }

    private void DecreaseEnemy1Amount(HealthSystem healthSystem, Action onDeath) // action delegate
    {
        // Debug.Log("--Enemy1CurrentAmount");
        --Enemy1CurrentAmount;
        if (Enemy1CurrentAmount < 0)
        {
            Enemy1CurrentAmount = 0;
        }
        healthSystem.OnTriggerHealthAsZero -= onDeath;
    }

    private void DecreaseEnemy4Amount(HealthSystem healthSystem, Action onDeath) // action delegate
    {
        // Debug.Log("--Enemy1CurrentAmount");
        --Enemy4CurrentAmount;
        if (Enemy4CurrentAmount < 0)
        {
            Enemy4CurrentAmount = 0;
        }
        healthSystem.OnTriggerHealthAsZero -= onDeath;
    }

    private void DecreaseEnemy2Amount(HealthSystem healthSystem, Action onDeath) // action delegate
    {
        --Enemy2CurrentAmount;
        if (Enemy2CurrentAmount < 0)
        {
            Enemy2CurrentAmount = 0;
        }
        healthSystem.OnTriggerHealthAsZero -= onDeath;
    }
    private void DecreaseEnemy3Amount(HealthSystem healthSystem, Action onDeath) // action delegate
    {
        --Enemy3CurrentAmount;
        if (Enemy3CurrentAmount < 0)
        {
            Enemy3CurrentAmount = 0;
        }
        healthSystem.OnTriggerHealthAsZero -= onDeath;
    }

    private Vector3 SpawnEnemyPosition(Vector3 safetyPosition)
    {
        int attempt = 10;
        while (attempt > 0)
        {
            int decide = UnityEngine.Random.Range(0, 4);

            float outsideDistance = 100f;

            float xScreenPos = 0;
            float yScreenPos = 0;

            Vector3 screenPos = Vector3.zero;

            if (decide == 0)
            {
                xScreenPos = -1 * outsideDistance;
                yScreenPos = UnityEngine.Random.Range(-1 * outsideDistance, Screen.height + outsideDistance);
            }
            else if (decide == 1)
            {
                xScreenPos = Screen.width + outsideDistance;
                yScreenPos = UnityEngine.Random.Range(-1 * outsideDistance, Screen.height + outsideDistance);
            }
            else if (decide == 2)
            {
                xScreenPos = UnityEngine.Random.Range(0 - outsideDistance, Screen.width + outsideDistance);
                yScreenPos = -1 * outsideDistance;
            }
            else if (decide == 3)
            {
                xScreenPos = UnityEngine.Random.Range(0 - outsideDistance, Screen.width + outsideDistance);
                yScreenPos = Screen.height + outsideDistance;
            }
            screenPos.x = xScreenPos;
            screenPos.y = yScreenPos;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

            PathNode_S pathNode = gridMap.pathFinding.getGrid().getNodeTypeByWorldPosition(worldPos);
            if (pathNode.getIsWalkable() == true)
                return worldPos;
            else
                --attempt;
            }
        return safetyPosition;
    }
}
