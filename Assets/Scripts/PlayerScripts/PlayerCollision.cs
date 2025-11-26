using UnityEngine;
using System;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] ItemsSpawner itemsSpawner;
    private MyCustomEventHeartArgs myCustomEventHeartArgs;

    private void Start()
    {
        myCustomEventHeartArgs = itemsSpawner.getMyCustomEventHeartArgs();
    }

    private void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D Col)
    {
        
    }
    private void OnTriggerEnter2D(Collider2D Col)
    {
        if (Col.gameObject.CompareTag("HeartTag"))
        {
            // Debug.Log("nguoi choi da nhat duoc HEART");
            myCustomEventHeartArgs.currentAmountHeart--;
            Col.gameObject.GetComponent<HeartFunction>().PlayerHeartHeal();
            Col.gameObject.GetComponent<HeartFunction>().pointer.get_WindowPointer().RemovePointer(Col.gameObject.GetComponent<HeartFunction>().pointer);
            Destroy(Col.gameObject);
        }

        if (Col.gameObject.CompareTag("RifleGunTag"))
        {
            // Debug.Log("Người chơi đã nhặt được Rifle Gun");

            Col.gameObject.transform.transform.parent.SetParent(gameObject.transform.Find("RifleGunSlot"));
            Col.gameObject.transform.parent.GetComponent<FireBullet_S>().enabled = true;
            Col.gameObject.transform.parent.GetComponent<weaponRotation_S>().enabled = true;

            Col.gameObject.transform.parent.transform.position = Col.gameObject.transform.parent.parent.transform.position;
            GameObject ClonePlayerGameObject = Col.gameObject.transform.parent.parent.parent.gameObject;
            Col.gameObject.transform.parent.parent.transform.localScale = new Vector3(1f / ClonePlayerGameObject.transform.localScale.x, 1f / ClonePlayerGameObject.transform.localScale.x, 1f);

            Col.gameObject.transform.parent.GetComponent<weaponRotation_S>().pointer.get_WindowPointer().RemovePointer(Col.gameObject.transform.parent.GetComponent<weaponRotation_S>().pointer);

            Debug.Log(Col.gameObject.transform.parent.parent.name);
            Debug.Log(Col.gameObject.transform.parent.parent.transform.position);

            // Debug.Log(Col.gameObject.name); // CollisionArea
            // Debug.Log(Col.gameObject.transform.parent.name); // WeaponRifleGun
            // Debug.Log(Col.gameObject.transform.parent.parent.name); // RifleGunSlot
            // Debug.Log(Col.gameObject.transform.parent.parent.parent.name); // Player
        }
    }
}
