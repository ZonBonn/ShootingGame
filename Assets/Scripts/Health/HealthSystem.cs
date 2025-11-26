using System;

public class HealthSystem
{
    private int health;
    private int maxHealth;

    public Action OnTriggerHealthAsZero;

    public event EventHandler OnChangedHealth;

    public HealthSystem(int maxHealth)
    {
        this.maxHealth = maxHealth;
        health = maxHealth;
    }

    public int GetHealth()
    {
        return health;
    }

    public float GetHealthNormalized() // chuẩn hóa hp theo thang 0->1 vì maxHealth/maxHealth == 1
    {
        return (float)health / maxHealth;
    }

    public void Damage(int damageAmount)
    {
        health -= damageAmount;
        if (health <= 0)
        {
            health = 0;
            OnTriggerHealthAsZero.Invoke();
        }
        if(OnChangedHealth != null) OnChangedHealth(this, EventArgs.Empty);
    }

    public void Heal(int healAmount)
    {
        health += healAmount;
        if (health > maxHealth)
        {
            health = maxHealth;
        }
        if(OnChangedHealth != null) OnChangedHealth(this, EventArgs.Empty);
    }
}
