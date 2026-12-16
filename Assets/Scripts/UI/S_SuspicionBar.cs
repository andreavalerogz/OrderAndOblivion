using UnityEngine;
using UnityEngine.UI;

public class S_SuspicionBar : MonoBehaviour
{
    [SerializeField] private Slider suspicionBar;
    [SerializeField] private Animator suspitionGauge;
    private int maxValueSlider = 100;
    // START
    private void Start()
    {
        if(GameManager.instance != null)
        {
            GameManager.instance.onSuspicionChanged += UpdateBar; // suscribe to the event
            UpdateBar(GameManager.instance.suspicionValue);
        }
    }

     /*
    private void OnDisable()
    {
        if(GameManager.instance != null)
        {
            GameManager.instance.onSuspicionChanged -= UpdateBar; // UN-suscribe to the event
        }
    }
     */

    // UPDATE BAR
    private void UpdateBar(float newSuspicionValue)
    {
        suspitionGauge.SetTrigger("changed");
        Debug.Log("updating suspicion bar value: " + newSuspicionValue / maxValueSlider);
        suspicionBar.value = newSuspicionValue / maxValueSlider;
    }
}
