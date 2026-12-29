using System;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int money = 20000;
    public float hour = 9f;
    public int repairSkill = 1;
    public int tradeSkill = 1;
}

public class GameSaveSystem : MonoBehaviour
{
    private string SavePath => Path.Combine(Application.persistentDataPath, "career_01.json");
    private float autosaveTimer;

    private void Start() => Load();

    private void Update()
    {
        autosaveTimer += Time.unscaledDeltaTime;
        if (autosaveTimer < 60f) return;
        autosaveTimer = 0f;
        Save();
    }

    public void Save()
    {
        var data = new SaveData();
        var economy = FindObjectOfType<GameEconomy>();
        var clock = FindObjectOfType<GameClock>();
        if (economy != null) data.money = economy.Money;
        if (clock != null) data.hour = clock.Hour;
        try { File.WriteAllText(SavePath, JsonUtility.ToJson(data, true)); }
        catch (Exception e) { Debug.LogError($"Ошибка сохранения: {e.Message}"); }
    }

    public void Load()
    {
        if (!File.Exists(SavePath)) return;
        try
        {
            var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (data == null) return;
            FindObjectOfType<GameEconomy>()?.SetMoneyForLoad(data.money);
            FindObjectOfType<GameClock>()?.SetHour(data.hour);
        }
        catch (Exception e) { Debug.LogError($"Ошибка загрузки: {e.Message}"); }
    }

    private void OnApplicationPause(bool paused) { if (paused) Save(); }
    private void OnApplicationQuit() => Save();
}