using TMPro;
using UnityEngine;

public class S_Clock : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hourText;

    private float minutesPerDay = 10f;
    private float startHour = 7f;
    private float currentHour;
    private float secondPerMinute = 60f;

    void Start()
    {
        currentHour = startHour;
    }

    // Update is called once per frame
    void Update()
    {
        if (S_HUDManager.instance.isPaused) return;

        float hoursPerSecond = 24f / (minutesPerDay * secondPerMinute);
        currentHour += Time.deltaTime * hoursPerSecond;

        if(currentHour >= 24f)
        {
            currentHour -= 24f;
            GameManager.instance.day++;
        }

        updateTimeUI();
    }

    void updateTimeUI()
    {
        int hours = Mathf.FloorToInt(currentHour);
        int minutes = Mathf.FloorToInt((currentHour - hours) * secondPerMinute);

        minutes = (minutes /10) * 10;

        hourText.text = $"{hours:00}:{minutes:00}";

    }
}
