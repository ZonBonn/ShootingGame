// C2: cách này di chuyển tốt hơn không bị giật giật NV khi cố gắng đi ra ngoài
// QUY TRÌNH C2: Tính toán vị trí -> vượt giới hạn -> vẫn vị trí tại giới hạn -> loop @@@HAY@@@
// QUY TRÌNH C1: Di chuyển -> vượt quá giới hạn -> kéo lại về -> loop
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMove_S : MonoBehaviour
{
    // Move
    public float moveSpeed;
    float xDirection;
    float yDirection;
    public char currentDirection;

    private HealthHandler healthHandlder;

    private void Start() {
        healthHandlder = gameObject.GetComponent<HealthHandler>();
    }
    void FixedUpdate()
    {
        if (healthHandlder.GetHealthSystem().GetHealth() == 0)
            return;

        xDirection = Input.GetAxisRaw("Horizontal");
        yDirection = Input.GetAxisRaw("Vertical");

        // Tính vị trí mới, check vị trí mới trước này liệu có vượt quá chưa ?
        Vector3 newPos = transform.position; // lấy vị trí hiện tại
        newPos.x += xDirection * moveSpeed * Time.deltaTime; // cộng với các nước tiếp theo tùy theo player bấm nút
        newPos.y += yDirection * moveSpeed * Time.deltaTime; // cộng với các nước tiếp theo tùy theo player bấm nút

        // Check hợp lệ ?
        if (newPos.x > 19.75f && xDirection == 1)
            newPos.x = 19.75f;
        if (newPos.x < -19.75f && xDirection == -1)
            newPos.x = -19.75f;

        if (newPos.y > 9.75f && yDirection == 1)
            newPos.y = 9.75f;
        if (newPos.y < -9f && yDirection == -1)
            newPos.y = -9f;

        // Gán lại vị trí mới
        currentDirectionFunc();
        transform.position = newPos;
    }
    private void currentDirectionFunc()
    {
        if (xDirection == 1)
        {
            currentDirection = 'D';
        }
        else if (xDirection == -1)
        {
            currentDirection = 'A';
        }
        else if (yDirection == 1)
        {
            currentDirection = 'W';
        }
        else if (yDirection == -1)
        {
            currentDirection = 'S';
        }
        else
        {
            currentDirection = '0';
        }
    }
}
