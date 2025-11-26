using UnityEngine;

public class HeartFunction : MonoBehaviour
{
    public HealthHandler playerHealthHandler;
    public HealthSystem playerHealthSystem;

    // public PlayerCollision playerCollision;

    public Window_Pointer.Pointer pointer;

    private void Start()
    {
        playerHealthSystem = playerHealthHandler.GetHealthSystem();
    }

    public void PlayerHeartHeal()
    {
        // Debug.Log("Healed 20");
        playerHealthSystem.Heal(70);
    }
}
