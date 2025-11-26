using UnityEngine;

public class FPS : MonoBehaviour
{
    private float time = 1f;
    private float coolDown;
    private void Start()
    {
        coolDown = time;
    }

    private void Update()
    {
        coolDown -= Time.deltaTime;
        if (coolDown <= 0)
        {
            Debug.Log(1 / Time.deltaTime+" FPS");
            coolDown = time;
        }
    }
}
