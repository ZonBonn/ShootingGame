using UnityEngine;

public class HealthHandler : MonoBehaviour, IDamageable
{
    [SerializeField] public Transform pfHealthBar;
    private HealthBar healthBar;
    private HealthSystem healthSystem = new HealthSystem(100);
    private Transform HealthBarTransform;

    private void Start()
    {
        HealthBarTransform = Instantiate(pfHealthBar, transform.position, Quaternion.identity/*, this.gameObject.transform*/);
        healthBar = HealthBarTransform.GetComponent<HealthBar>();
        HealthBarTransform.transform.SetParent(gameObject.transform);
        healthBar.SetUp(healthSystem);
    }

    private void Update()
    {
        HealthBarTransform.transform.position = this.gameObject.transform.position;

        // Test Function
        // if (Input.GetKeyDown(KeyCode.J))
        // {
        //     healthSystem.Damage(20);
        // }
        // if (Input.GetKeyDown(KeyCode.K))
        // {
        //     healthSystem.Heal(20);
        // }
    }

    public HealthSystem GetHealthSystem()
    {
        return healthSystem;
    }

    // ================== INTERFACE ===================
    public void Damageable(int damageAmount)
    {
        healthSystem.Damage(damageAmount);
    }
}
