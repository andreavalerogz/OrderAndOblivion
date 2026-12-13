using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class S_Clock : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI hourText;

    private float minutesPerDay = 10f;
    private float startHour = 7f;
    private float currentHour;
    private float secondPerMinute = 60f;


    void Start()
    {
        currentHour = startHour;
        GameManager.instance.onDayStarted += restart;
    }

    private void OnDisable()
    {
        GameManager.instance.onDayStarted -= restart;
    }

    void Update()
    {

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

    void restart(int day)
    {
        currentHour = startHour;
    }
}
