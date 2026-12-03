using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // SINGLETON
    public static GameManager instance;
    private void Awake()
    {
        if (instance != null && instance != this) // destroy if we already have one
        {
            Destroy(gameObject);
            return;
        }
        instance = this; // instance and dont destroy just in case
        DontDestroyOnLoad(gameObject);
    }

    // EVENTS 
    public event Action<float> onSuspicionChanged;
    public event Action<float> onRebellionChanged;
    public event Action<int> onDayChanged;

    // DATOS : GAME STATE
    [SerializeField] private GameState currentState = new GameState();

    // VALUES
    public float suspicionValue
    {
        get
        {
            return currentState.suspicionValue; // getter
        }
        set
        {
            currentState.suspicionValue = Mathf.Clamp(value, 0f, 100f);
            onSuspicionChanged?.Invoke(currentState.suspicionValue); // si cambia, setteamos
        }
    }
    public float rebellionValue
    {
        get
        {
            return currentState.rebellionValue; // getter
        }
        set
        {
            currentState.rebellionValue = Mathf.Clamp(value, 0f, 100f);
            onRebellionChanged?.Invoke(currentState.rebellionValue); 
        }
    }
    public int day
    {
        get
        {
            return currentState.day;
        }
        set
        {
            onDayChanged?.Invoke(currentState.day);
        }
    }

}
