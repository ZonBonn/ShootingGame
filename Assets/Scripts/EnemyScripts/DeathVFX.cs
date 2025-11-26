using UnityEngine;

public class DeathVFX : MonoBehaviour
{
    public GameObject BloodExplosion;

    private HealthSystem healthSystem;

    private void Start()
    {
        healthSystem = gameObject.GetComponent<HealthHandler>().GetHealthSystem();
        healthSystem.OnTriggerHealthAsZero += () =>
        {
            PlayVFX();
            Destroy(gameObject);
        };
    }

    private void Update()
    {
        
    }
    

    private void PlayVFX()
    {
        GameObject cloneBloodExplostion = Instantiate(BloodExplosion, gameObject.transform.position, Quaternion.identity);
        Destroy(cloneBloodExplostion, 2f);
    }
}
