using UnityEngine;

public class PlayerPointer : MonoBehaviour
{
    [SerializeField] private Window_Pointer window_Pointer; // create với cái window_Pointer này để nó hiển thị trên màn hình người chơi

    [SerializeField] Sprite customCrossSprite;
    [SerializeField] Sprite customArrowSprite;



    void Start()
    {
        
    }

    void Update()
    {

    }

    public Window_Pointer getWindow_Pointer()
    {
        return window_Pointer;
    }
}
