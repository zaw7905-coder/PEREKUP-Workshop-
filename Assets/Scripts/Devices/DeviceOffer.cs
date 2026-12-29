using UnityEngine;

public class DeviceOffer : MonoBehaviour
{
    [SerializeField] private string deviceId = "iphone_11";
    [SerializeField] private int askingPrice = 3000;
    [SerializeField] private bool isOwnedByPlayer;

    public void Buy()
    {
        var definition = DeviceCatalog.Find(deviceId);
        var economy = FindObjectOfType<GameEconomy>();
        if (definition == null || economy == null || isOwnedByPlayer) return;
        if (!economy.Spend(askingPrice)) { Debug.Log("Недостаточно денег."); return; }
        isOwnedByPlayer = true;
        Debug.Log($"Куплено: {definition.brand} {definition.model} за {askingPrice:N0} ₽");
    }

    public void Sell()
    {
        var definition = DeviceCatalog.Find(deviceId);
        var economy = FindObjectOfType<GameEconomy>();
        if (definition == null || economy == null || !isOwnedByPlayer) return;
        economy.AddMoney(definition.referencePriceRub);
        isOwnedByPlayer = false;
        Debug.Log($"Продано за {definition.referencePriceRub:N0} ₽");
    }

    public string GetDescription()
    {
        var definition = DeviceCatalog.Find(deviceId);
        return definition == null ? "Неизвестное устройство" : $"{definition.brand} {definition.model}";
    }
}