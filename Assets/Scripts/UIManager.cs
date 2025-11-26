using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverPannel;
    private Button replayButton;
    
    private void Start()
    {
        replayButton = gameOverPannel.transform.Find("ReplayButton").GetComponent<Button>();
        replayButton.onClick.AddListener(OnReplayButtonClicked); // dùng lamba bọc hàm nếu hàm có tham số
    }

    public void ShowGameOverPannel(bool isShow)
    {
        gameOverPannel.SetActive(isShow);
    }

    private void OnReplayButtonClicked()
    {
        // Debug.Log("Replay Button Clicked");
        // reload scene
        ShowGameOverPannel(false);
        SceneManager.LoadScene("SampleScene");
    }
}
