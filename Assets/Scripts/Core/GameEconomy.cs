using UnityEngine;

public class GameEconomy : MonoBehaviour
{
    [SerializeField] private int startingMoney = 20000;
    public int Money { get; private set; }

    private void Awake() => Money = Mathf.Max(0, startingMoney);
    public bool CanAfford(int amount) => amount >= 0 && Money >= amount;

    public bool Spend(int amount)
    {
        if (!CanAfford(amount)) return false;
        Money -= amount;
        FindObjectOfType<GameSaveSystem>()?.Save();
        return true;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        Money = amount > int.MaxValue - Money ? int.MaxValue : Money + amount;
        FindObjectOfType<GameSaveSystem>()?.Save();
    }

    public void SetMoneyForLoad(int amount) => Money = Mathf.Max(0, amount);
}