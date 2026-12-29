using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    [SerializeField] private bool showDebugHud = true;

    private void Awake()
    {
        Ensure<GameSaveSystem>("SaveSystem");
        Ensure<GameClock>("GameClock");
        Ensure<GameEconomy>("Economy");
        Ensure<DeviceMarket>("DeviceMarket");
    }

    private static T Ensure<T>(string objectName) where T : Component
    {
        var existing = FindObjectOfType<T>();
        return existing != null ? existing : new GameObject(objectName).AddComponent<T>();
    }

    private void OnGUI()
    {
        if (!showDebugHud) return;
        var economy = FindObjectOfType<GameEconomy>();
        var clock = FindObjectOfType<GameClock>();
        if (economy == null || clock == null) return;
        GUI.Box(new Rect(12, 12, 230, 82), "ПЕРЕКУП: Своя мастерская");
        GUI.Label(new Rect(24, 40, 210, 22), $"Баланс: {economy.Money:N0} ₽");
        GUI.Label(new Rect(24, 62, 210, 22), $"Время: {clock.FormattedTime}");
    }
}