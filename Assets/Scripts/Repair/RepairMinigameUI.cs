using UnityEngine;

public class RepairMinigameUI : MonoBehaviour
{
    [Range(0, 1)] public float progress;
    public int operationQuality = 100;
    private bool running;

    public void StartScreenRemoval()
    {
        progress = 0f;
        operationQuality = 100;
        running = true;
    }

    public void RepairStep()
    {
        if (!running) return;
        progress = Mathf.Clamp01(progress + Random.Range(0.12f, 0.24f));
        operationQuality = Mathf.Max(0, operationQuality - Random.Range(1, 5));
        if (progress >= 1f)
        {
            running = false;
            Debug.Log($"Этап завершён. Условное качество операции: {operationQuality}%");
        }
    }

    private void OnGUI()
    {
        if (!running) return;
        GUI.Box(new Rect(Screen.width / 2f - 140, 70, 280, 100), "Снятие дисплея");
        GUI.Label(new Rect(Screen.width / 2f - 125, 105, 250, 22), $"Прогресс: {progress:P0}");
        if (GUI.Button(new Rect(Screen.width / 2f - 125, 135, 250, 25), "Шаг ремонта")) RepairStep();
    }
}