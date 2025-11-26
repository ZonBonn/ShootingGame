using System;
using UnityEngine;

public class RollSkill_S : MonoBehaviour
{
    private playerMove_S refPlayerMove_S;
    [SerializeField] float rollSpeed;
    public bool isRolling = false; // dùng hàm Getter and Setter cũng được nhưng thôi code ngắn gọn thôi nên public
    public float coolDown;
    private float m_coolDown;

    public float maintainSkillTime;
    private float m_maintainSkillTime;

    // Event báo Roll Animation cho bên playerAnimation_S thực hiện Aniamtion
    public event Action onRollStart;
    public event Action onRollEnd;
    void Start()
    {
        refPlayerMove_S = gameObject.GetComponent<playerMove_S>();
    }

    void Update()
    {
        rollSkillActive();
        remainingSkillandNormallyState();
    }
    private void rollSkillActive()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isRolling == false && m_coolDown <= 0 && refPlayerMove_S.currentDirection != '0')
        {
            onRollStart.Invoke(); // gọi onRollStart
            refPlayerMove_S.moveSpeed += rollSpeed;
            isRolling = true;
            m_coolDown = coolDown;
            m_maintainSkillTime = maintainSkillTime;
        }
    }
    private void remainingSkillandNormallyState()
    {
        if (isRolling == true && m_maintainSkillTime <= 0)
        {

            refPlayerMove_S.moveSpeed -= rollSpeed;
            isRolling = false;
            onRollEnd.Invoke(); // gọi onRollEnd
        }
        else
        {
            m_maintainSkillTime -= Time.deltaTime;
            m_coolDown -= Time.deltaTime;
        }
    }
}
