using Unity.VisualScripting;
using UnityEngine;
using System;

public class playerAnimation_S : MonoBehaviour
{
    private SpriteRenderer refSpriteRendererCharacterOBJ;
    private SpriteRenderer refSpriteRenderer;
    private char refCurrentDirection; // a variable of playerMove_S;
    private RollSkill_S refRollSkill_S; // reference to file script RollSkill_S;

    // - ARRIES FOR ANIMATION AND VARIABLES FOR ANIMATION 
    // Idle Animation
    public Sprite[] spriteArrIDLE = new Sprite[6];
    private int idxBodyIDLE = 0;
    [SerializeField] float bodyFrameIDLE = 0.13f;
    private float m_bodyFrameIDLE;

    // Walk Animation
    public Sprite[] spriteArrWALK = new Sprite[8];
    private int idxBodyWALK;
    [SerializeField] float bodyFrameWALK;
    private float m_bodyFrameWALK;

    // Roll Animation
    public Sprite[] spriteArrROLL = new Sprite[5];
    private int idxBodyROLL;
    [SerializeField] float bodyFrameROLL;
    private float m_bodyFrameROLL;
    private bool isPlayingRoll = false;

    // Die Animation
    public Sprite[] spriteArrDIE = new Sprite[10];
    public int idxBodyDIE;
    public float bodyFrameDIE;
    public float m_bodyFrameDIE;
    public bool isDied;
    public bool DoneOnce = false;

    // weapon Animation IDLE vars
    public SpriteRenderer refWeaponSpriteRenderer;
    public weaponAnimation_S refWeaponAnimation_S;

    // Health
    private HealthHandler healthHandler;

    public Action OnTriggerAfterPlayerDeath;

    public UIManager uiManager;

    void Start()
    {
        refSpriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        // this.gameObject.transform.Translate(5, 0, 0);

        // RollSKill_S
        refRollSkill_S = gameObject.GetComponent<RollSkill_S>();
        bodyFrameROLL = refRollSkill_S.maintainSkillTime / spriteArrROLL.Length;

        // đăng ký sự kiện cho roll  animation
        refRollSkill_S.onRollStart += startRollAnimation; //onRollStart được chạy bên RollSkill_S thì các hàm được đăng ký: startRollAnimation sẽ chạy
        refRollSkill_S.onRollEnd += stopRollAnimation; // tương tự

        // reference weapon Animation IDLE vars
        refSpriteRendererCharacterOBJ = gameObject.transform.Find("Character").GetComponent<SpriteRenderer>();

        // health
        healthHandler = gameObject.GetComponent<HealthHandler>();
        healthHandler.GetHealthSystem().OnTriggerHealthAsZero += () => {
            isDied = true;
            // show game Over pannel
            uiManager.ShowGameOverPannel(true);
        };
    }
    private void Update()
    {
        if (DoneOnce == true) // DoneOnce == sau khi thực hiện xong animation death;
        {
            return;
        }

        LeftOrRightDirection(); // nhân vật hướng trái hoặc phải ?
        refCurrentDirection = this.gameObject.GetComponent<playerMove_S>().currentDirection;

        // IDLE Animation
        if (refCurrentDirection == '0' && refRollSkill_S.isRolling == false && isDied == false)
        {
            m_bodyFrameIDLE -= Time.deltaTime;
            if (m_bodyFrameIDLE <= 0)
            {
                refSpriteRendererCharacterOBJ.sprite = spriteArrIDLE[idxBodyIDLE];
                idxBodyIDLE++;
                if (idxBodyIDLE == spriteArrIDLE.Length) // % .spriteArrIDLE cũng được thay vì set 0
                {
                    idxBodyIDLE = 0;
                }
                m_bodyFrameIDLE = bodyFrameIDLE;
            }

            // RESET OTHERS ANIMATION, để khi tới lượt của các Ani đó thì không bị "bắt đầu tiếp nhảy frame" 
            // Walk Ani
            idxBodyWALK = 0;
            m_bodyFrameWALK = bodyFrameWALK;

            // Die Ani
            idxBodyDIE = 0;
            m_bodyFrameDIE = bodyFrameDIE;
            isDied = false;
            DoneOnce = false;

        }

        else if ((refCurrentDirection == 'A' || refCurrentDirection == 'S' ||
        refCurrentDirection == 'D' || refCurrentDirection == 'W') && refRollSkill_S.isRolling == false && isDied == false)// WALK Animation
        {
            m_bodyFrameWALK -= Time.deltaTime;
            if (m_bodyFrameWALK <= 0)
            {
                refSpriteRendererCharacterOBJ.sprite = spriteArrWALK[idxBodyWALK];
                ++idxBodyWALK;
                if (idxBodyWALK == spriteArrWALK.Length)
                {
                    idxBodyWALK = 0;
                }
                m_bodyFrameWALK = bodyFrameWALK;
            }

            // RESET OTHERS ANIMATION
            // Idle Ani
            idxBodyIDLE = 0;
            m_bodyFrameIDLE = bodyFrameIDLE;

            // Die Ani
            idxBodyDIE = 0;
            m_bodyFrameDIE = bodyFrameDIE;
            isDied = false;
            DoneOnce = false;
        }

        else if (isPlayingRoll == true && isDied == false) // ROLL Animation
        {
            playRollAnimation();
        }
        else if (isDied == true && DoneOnce == false) // DIE Animation
        {
            DieAnimationFunc();
        }
    }

    // Roll Animation FUNCTION EVENT
    private void startRollAnimation()
    {
        isPlayingRoll = true;
        idxBodyROLL = 0;
        m_bodyFrameROLL = bodyFrameROLL;
    }
    private void stopRollAnimation()
    {
        isPlayingRoll = false;
    }
    private void playRollAnimation()
    {
        m_bodyFrameROLL -= Time.deltaTime;
        if (m_bodyFrameROLL <= 0)
        {
            refSpriteRendererCharacterOBJ.sprite = spriteArrROLL[idxBodyROLL];
            idxBodyROLL = (idxBodyROLL + 1) % spriteArrROLL.Length;
            m_bodyFrameROLL = bodyFrameROLL;
        }
        else
        {
            // RESET OTHERS ANIMATION 
            idxBodyIDLE = 0;
            m_bodyFrameIDLE = bodyFrameIDLE;

            idxBodyWALK = 0;
            m_bodyFrameWALK = bodyFrameWALK;

            idxBodyDIE = 0;
            m_bodyFrameDIE = bodyFrameDIE;
            isDied = false;
            DoneOnce = false;
        }
    }

    // Die Function Animation
    private void DieAnimationFunc()
    {
        m_bodyFrameDIE -= Time.deltaTime;
        if (m_bodyFrameDIE <= 0 && DoneOnce == false)
        {
            refSpriteRendererCharacterOBJ.sprite = spriteArrDIE[idxBodyDIE];
            idxBodyDIE = (idxBodyDIE + 1) % spriteArrDIE.Length;
            if (idxBodyDIE == spriteArrDIE.Length - 1)
            {
                OnTriggerAfterPlayerDeath.Invoke();
                DoneOnce = true;
                isDied = false;
            }
            m_bodyFrameDIE = bodyFrameDIE;
        }
        else
        {
            idxBodyIDLE = 0;
            m_bodyFrameIDLE = bodyFrameIDLE;

            idxBodyWALK = 0;
            m_bodyFrameWALK = bodyFrameWALK;

            idxBodyROLL = 0;
            m_bodyFrameROLL = bodyFrameROLL;
        }
    }


    private void LeftOrRightDirection()
    {
        if (refCurrentDirection == 'A')
        {
            refSpriteRendererCharacterOBJ.gameObject.transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (refCurrentDirection == 'D')
        {
            refSpriteRendererCharacterOBJ.gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}


// WRONG CODE
    // Jump Animation (tạm thời bỏ game top down mà)
    // public Sprite[] spriteArrJUMP = new Sprite[5];
    // private int idxBodyJUMP;
    // [SerializeField] float bodyFrameJUMP;
    // private float m_bodyFrameJUMP;