using UnityEngine;
using System;

public class HealthBar : MonoBehaviour
{
    private HealthSystem healthSystem;
    private Transform barHealth;

    // truyền healsystem từ bên ngoài vào thì khi truy cập giảm máu không phải truy cập từ HealthBar -> HealthSystem -> giảm Hp, 
    //mà truy cập thẳng tới HealthSystem
    public void SetUp(HealthSystem healthSystem) // kế thừa monoBehaviour thì constructor sẽ bị bỏ, qua tạo hàm constructor thủ công
    {
        this.healthSystem = healthSystem;
        healthSystem.OnChangedHealth += TriggerHealChanged;
    }
    private void Start()
    {
        barHealth = gameObject.transform.Find("Health");
    }

    private void Update()
    {

    }

    private void TriggerHealChanged(object sender, EventArgs e)
    {
        barHealth.localScale = new Vector3(healthSystem.GetHealthNormalized(), 1f);
    }

    
}
