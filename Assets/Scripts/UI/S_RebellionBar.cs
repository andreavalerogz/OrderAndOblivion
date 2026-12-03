using UnityEngine;
using UnityEngine.UI;

public class S_RebellionBar : MonoBehaviour
{
    [SerializeField] private Slider rebellionBar;
    private int maxValueSlider = 100;
    // START
    private void Start()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.onRebellionChanged += UpdateBar; // suscribe to the event
            UpdateBar(GameManager.instance.rebellionValue);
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
    private void UpdateBar(float newRebellionValue)
    {
        Debug.Log("updating rebellion bar value: " + newRebellionValue / maxValueSlider);
        rebellionBar.value = newRebellionValue / maxValueSlider;
    }
}

