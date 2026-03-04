using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;

public class ItemsSpawner : MonoBehaviour
{
    [SerializeField] private GameObject SpawnerThingsContainer;

    [SerializeField] private GameObject RifleGun;
    [SerializeField] private GameObject Heart;

    [SerializeField] private GridMap gridMap;
    [SerializeField] private HealthHandler playerHealthHandler;

    // [SerializeField] private PlayerCollision playerCollision;
    [SerializeField] private playerAnimation_S playerAnimation_S;
    // [SerializeField] private weaponRotation_S weaponRotation_S;

    private TimerGeneric timerGeneric;

    // Window Pointer
    public PlayerPointer playerPointer;
    public Sprite arrowSprite;

    // nơi lưu trữ dữ liệu cho số lượng tim và súng các thứ vv muốn thay đổi thì thay đổi từ cái này
    private MyCustomEventRifleGunArgs myCustomEventRifleGunArgs = new MyCustomEventRifleGunArgs();
    private MyCustomEventHeartArgs myCustomEventHeartArg = new MyCustomEventHeartArgs();

    private void Awake()
    {
        timerGeneric = gameObject.GetComponent<TimerGeneric>();

        timerGeneric.SetTimer<MyCustomEventRifleGunArgs>(100f, false, (object sender, MyCustomEventRifleGunArgs myCustomEventRifleGunArgs) =>
        {
            if (myCustomEventRifleGunArgs.maxAmountRifle > myCustomEventRifleGunArgs.currentAmountRifle)
                myCustomEventRifleGunArgs.isShouldContinue = true;
            else
            {
                myCustomEventRifleGunArgs.isShouldContinue = false;
                return myCustomEventRifleGunArgs.isShouldContinue;
            }
            SpawnerItems(OnRifleGunSpawnChanged, RifleGun, myCustomEventRifleGunArgs);

            return myCustomEventRifleGunArgs.isShouldContinue;
        }
        , myCustomEventRifleGunArgs);

        timerGeneric.SetTimer(30f, false, (object sender, MyCustomEventHeartArgs myCustomEventHeartArgs) =>
        {
            // xử lý phần return true or false để tiếp tục chạy loop hay không
            if (myCustomEventHeartArgs.currentAmountHeart < myCustomEventHeartArg.maxAmountHeart)
            {
                myCustomEventHeartArgs.isShouldContinue = true;
            }
            else
            {
                myCustomEventHeartArgs.isShouldContinue = true;
                return myCustomEventHeartArgs.isShouldContinue;
            }

            if (myCustomEventHeartArgs.currentAmountHeart < myCustomEventHeartArg.maxAmountHeart)
                SpawnerItems(OnHeartSpawnChanged, Heart, myCustomEventHeartArgs);
            return true;
        }, myCustomEventHeartArg);
    }

    // xử lý tùy theo mà cái EventArgs truyền vào (mỗi cái EventArgs thì lại có một cách xử lý riêng)
    private delegate void HandlerEventArgsDelegate<T>(T myCustomEventArgs, GameObject cloneGameObject); // Delegate này cho phép truyền hành vi xử lý riêng cho từng loại item vào cùng một hàm spawn chung
    private void SpawnerItems<T>(HandlerEventArgsDelegate<T> handlerEventArgsDelegate, GameObject gameObject, T args) where T : EventArgs
    {
        GameObject cloneGameObject = Instantiate(gameObject, ItemSpawnPosition(), Quaternion.identity);
        handlerEventArgsDelegate.Invoke(args, cloneGameObject); // truyền hai giá trị nay cho hàm On...SpawnChanged để nó xử lý nó được đăng ký bằng cách truyền vào delegate chứ không phải đăng ký += 

        cloneGameObject.transform.SetParent(SpawnerThingsContainer.transform, false); 
    }

    // hàm spawn thì các biến trong EventArgs sẽ thay đổi hàm này xử lý việc đó
    private void OnRifleGunSpawnChanged(MyCustomEventRifleGunArgs myCustomEventRifleGunArgs, GameObject cloneGameObject)
    {
        Sprite RifleGunSprite = cloneGameObject.GetComponent<SpriteRenderer>().sprite;
        var pointer = playerPointer.getWindow_Pointer().createNewPointer(cloneGameObject.transform.position, Color.white, Color.white, RifleGunSprite, arrowSprite, RifleGunSprite);

        // tùy chỉnh khi sinh Rifle Gun ra
        FireBullet_S fireBullet_S = cloneGameObject.GetComponent<FireBullet_S>();
        if(fireBullet_S != null) fireBullet_S.SetPlayerAnimation(this.playerAnimation_S);
        weaponRotation_S weaponRotation_S = cloneGameObject.GetComponent<weaponRotation_S>();
        if (weaponRotation_S != null) weaponRotation_S.SetPlayerAnimation(this.playerAnimation_S);
        cloneGameObject.GetComponent<FireBullet_S>().enabled = false;
        cloneGameObject.GetComponent<weaponRotation_S>().enabled = false;

        cloneGameObject.GetComponent<weaponRotation_S>().pointer = pointer;
        ++myCustomEventRifleGunArgs.currentAmountRifle;
    }
    private void OnHeartSpawnChanged(MyCustomEventHeartArgs myCustomEventHeartArgs, GameObject cloneGameObject)
    {
        Sprite HeartSprite = cloneGameObject.GetComponent<SpriteRenderer>().sprite;
        var pointer = playerPointer.getWindow_Pointer().createNewPointer(cloneGameObject.transform.position, Color.white, Color.white,
        HeartSprite, arrowSprite, HeartSprite);

        HeartFunction heartFunction = cloneGameObject.GetComponent<HeartFunction>();
        heartFunction.playerHealthHandler = this.playerHealthHandler;
        // heartFunction.playerCollision = this.playerCollision;
        heartFunction.pointer = pointer;

        ++myCustomEventHeartArgs.currentAmountHeart;
    }


    public void SpawnRifleGun(MyCustomEventRifleGunArgs myCustomEventRifleGunArgs) // đã được tích hợp vào bên trong SpawnerItems Function rồi 
    {
        Instantiate(RifleGun, ItemSpawnPosition(), Quaternion.identity);
        ++myCustomEventRifleGunArgs.currentAmountRifle;
    }

    public int getcurrentAmountRifle(MyCustomEventRifleGunArgs myCustomEventRifleGunArgs)
    {
        return myCustomEventRifleGunArgs.currentAmountRifle;
    }

    private Vector3 ItemSpawnPosition() // check vị trí spawn xem có hợp lệ ?
    {
        int attemp = 10;
        while (attemp > 0)
        {
            int xPos = UnityEngine.Random.Range(-19, 19);
            int yPos = UnityEngine.Random.Range(-9, 9);
            // Debug.Log("xPos: " + xPos + " yPos: " + yPos);
            PathNode_S pathNode_S = gridMap.getGrid().getNodeTypeByWorldPosition(new Vector3(xPos, yPos));
            if (pathNode_S.getIsWalkable() == true)
            {
                return new Vector3(xPos, yPos);
            }
            else
            {
                --attemp;
                continue;
            }
        }
        return new Vector3(-12, 4); // safety position
    }

    public MyCustomEventHeartArgs getMyCustomEventHeartArgs()
    {
        return myCustomEventHeartArg;
    }
}

// các dữ liệu của các item để spawn
public class MyCustomEventRifleGunArgs : EventArgs
{
    public bool isShouldContinue;
    public int maxAmountRifle = 1;
    public int currentAmountRifle;
}

public class MyCustomEventHeartArgs : EventArgs
{
    public bool isShouldContinue;
    public int maxAmountHeart = 2;
    public int currentAmountHeart;
}