using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using static UnityEngine.Rendering.DebugUI;


public class S_Inspection : MonoBehaviour
{
    [SerializeField] private GameObject inspectionLight;
    [SerializeField] private GameObject inspector;

    public float inspectionTime = 10f;
    [SerializeField] private float countdown;

    public bool inspection = false;
    private void Start()
    {
        GameManager.instance.onStateChanged += startInspection;
    }

    public void startInspection(OFFICE_STATE currentState)
    {
        if(currentState == OFFICE_STATE.Inspection)
        {
            setAlarm(true);
            inspectorStart();
            countdown = inspectionTime;
            if(S_HiddenCabinet.instance.isOpen)
            {
                Debug.Log("PILLADOOOO");
                GameManager.instance.suspicionValue += 30;
                GameManager.instance.rebellionValue -= 10;
            }
        }
        else
        {
            setAlarm(false);
            inspector.GetComponent<S_Inspector>().endInspection();
        }
    }

    private void Update()
    {
        if(inspection)
        {
            inspection = false;
            GameManager.instance.currentOfficeState = OFFICE_STATE.Inspection;
        }

        if (GameManager.instance.currentOfficeState == OFFICE_STATE.Inspection)
        {
            countdown -= Time.deltaTime;
            if (countdown < 0f)
            {
                GameManager.instance.currentOfficeState = OFFICE_STATE.None;
            }
        }
    }

    public void setAlarm(bool value)
    {
        inspectionLight.SetActive(value);
        // alarm sound
    }

    public void inspectorStart()
    {
        inspector.SetActive(true);
        inspector.GetComponent<S_Inspector>().startInspection();
    }

}
