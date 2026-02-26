using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class PlayerRealPosition : MonoBehaviour
{
    public static PlayerRealPosition Instance;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public Vector3 GetPlayerRealPosition()
    {
        return gameObject.transform.position;
    }
}
