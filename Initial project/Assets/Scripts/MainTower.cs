using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class MainTower : MonoBehaviour
{
    public int health = 100;
    public int maxHealth = 100;

    public Slider healthBar;

    private void Start()
    {
        health = maxHealth;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
    }

    public void GetDamage(int damage)
    {
        health -= damage;

        if (healthBar != null)
        {
            health = Mathf.Clamp(health, 0, maxHealth);
            healthBar.value = health;
        }

        if (health <= 0)
        {
            Destroy(gameObject);

#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#endif
        }
    }

}
