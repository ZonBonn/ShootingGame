using UnityEngine;

public class GameHandler : MonoBehaviour
{
    public UIManager uiManager;

    private void Awake()
    {
        uiManager.ShowGameOverPannel(false);
    }

    private void Start()
    {

    }
    

}
