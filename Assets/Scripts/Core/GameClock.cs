using UnityEngine;

public class GameClock : MonoBehaviour
{
    [Range(0, 24)] public float startHour = 9f;
    [Min(0.1f)] public float gameHoursPerRealMinute = 2f;
    public float Hour { get; private set; }
    public bool IsNight => Hour < 6f || Hour >= 20f;

    public string FormattedTime
    {
        get
        {
            int h = Mathf.FloorToInt(Hour) % 24;
            int m = Mathf.FloorToInt((Hour - Mathf.Floor(Hour)) * 60f);
            return $"{h:00}:{m:00}";
        }
    }

    private void Start() => Hour = startHour;

    private void Update()
    {
        Hour = Mathf.Repeat(Hour + Time.deltaTime / 60f * gameHoursPerRealMinute, 24f);
    }

    public void SetHour(float hour) => Hour = Mathf.Repeat(hour, 24f);
}