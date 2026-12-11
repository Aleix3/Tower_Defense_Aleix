using TMPro;
using UnityEngine;

public class PlayerEconomy : MonoBehaviour
{
    public static PlayerEconomy Instance;

    public int money;

    public TextMeshProUGUI moneyText;

    private void Awake()
    {
        Instance = this;
        moneyText.text = "$" + money.ToString();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        moneyText.text = "$"+ money.ToString();
    }

    public void RemoveMoney(int amount)
    {
        money -= amount;
        moneyText.text = "$" + money.ToString();
    }
}
