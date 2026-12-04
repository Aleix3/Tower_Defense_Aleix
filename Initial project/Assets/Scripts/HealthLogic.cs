using UnityEngine;
using UnityEngine.UI;
public class HealthLogic : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    public Slider healthBar;

    void Start()
    {
        health = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
    }

    public void RecibirDano(int dano)
    {
        health -= dano;
        health = Mathf.Clamp(health, 0, maxHealth);
        healthBar.value = health;

        if (health <= 0)
        {
            
        }
    }

}
