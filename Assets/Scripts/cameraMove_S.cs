using UnityEngine;

public class cameraMove_S : MonoBehaviour
{
    public GameObject refPlayer;

    float xPosCAM;
    float yPosCAM;
    void Start()
    {

    }


    void LateUpdate()
    {
        xPosCAM = refPlayer.gameObject.transform.position.x;
        yPosCAM = refPlayer.gameObject.transform.position.y;
        MaxDistanceCAM();
        gameObject.transform.position = new Vector3(xPosCAM, yPosCAM, -10);
    }
    private void MaxDistanceCAM()
    {
        if (yPosCAM >= 5)
        {
            yPosCAM = 5;
        }
        if (yPosCAM <= -5)
        {
            yPosCAM = -5;
        }
        if (xPosCAM >= 11.1f)
        {
            xPosCAM = 11.1f;
        }
        if (xPosCAM <= -11.1f)
        {
            xPosCAM = -11.1f;
        }
    }
}
