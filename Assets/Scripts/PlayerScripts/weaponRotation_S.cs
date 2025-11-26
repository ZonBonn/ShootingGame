using Unity.VisualScripting;
using UnityEngine;

public class weaponRotation_S : MonoBehaviour
{
    [SerializeField] private playerAnimation_S playerAnimation_S;
    private SpriteRenderer spriteRenderer;

    public Window_Pointer.Pointer pointer; // lưu tạm cái pointer vào đây tuy nó không có liên quan gì tới Weapon Rotation

    void Start()
    {
        // playerAnimation_S = gameObject.transform.parent.GetComponent<playerAnimation_S>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }


    void Update()
    {
        if (playerAnimation_S.DoneOnce == true)
            return;

        weaponRotation();
    }
    private void weaponRotation()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); // đổi vị trí chuột từ pixel sang tọa độ thế giới (world position)
        Vector2 lookDirec = mousePos - gameObject.transform.position;
        float angle = Mathf.Atan2(lookDirec.y, lookDirec.x) * Mathf.Rad2Deg;
        if (gameObject.transform.eulerAngles.z > 90 && gameObject.transform.eulerAngles.z < 270)
        {
            gameObject.transform.localScale = new Vector3(1, -1, 0);
        }
        else
        {
            gameObject.transform.localScale = new Vector3(1, 1, 0);
        }
        gameObject.transform.rotation = Quaternion.Euler(0, 0, angle);

    }
    
    public void SetPlayerAnimation(playerAnimation_S playerAnimation_S)
    {
        this.playerAnimation_S = playerAnimation_S;
    }
}
