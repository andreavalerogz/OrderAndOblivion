using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    [SerializeField] public bool ignoreSave = false;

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

        if (!ignoreSave && SaveSystem.existsGame())
        {
            currentState = SaveSystem.loadGame();
            Debug.Log("LOADED GAME.");
            updateGauges();
        }
        else
        {
            currentState = new GameState(); // Estado inicial por defecto
            Debug.Log("NEW GAME");
        }
    }

    private void Start()
    {
        currentState.officeState = OFFICE_STATE.None;
        S_HUDManager.instance.showGauges();
        startWorkDay(); // starts workday
    }

    // PLAYER
    [SerializeField] private GameObject Player;

    // TUTORIAL
    public bool isTutorial = false;
    public bool tutorialDone = false;

    // EVENTS 
    public event Action<float> onSuspicionChanged;
    public event Action<float> onRebellionChanged;
    public event Action onDayEnded;
    public event Action<GAMEOVER_REASON> onGameOver;
    public event Action<int> onDayStarted;

    public event Action<OFFICE_STATE> onStateChanged;

    // DATOS : GAME STATE
    [SerializeField] public GameState currentState;

    // LISTA DE DIAS : WORKDAYS (SO)
    [SerializeField] private List<SO_WorkDay> workDayList = new List<SO_WorkDay>();
    public SO_WorkDay currentWorkDay;

    // START DAY
    [SerializeField] private GameObject bookSpawner;
    public bool gameOver = false;
    bool dayEnding = false; // for it not to end 2 times

    // VALUES
    public float suspicionValue
    {
        get
        {
            return currentState.suspicionValue; // getter
        }
        set
        {
            if (isTutorial) return;
            currentState.suspicionValue = Mathf.Clamp(value, 0f, 100f);
            checkConditionOver();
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
            if (isTutorial) return;
            currentState.rebellionValue = Mathf.Clamp(value, 0f, 100f);
            checkConditionOver();
            onRebellionChanged?.Invoke(currentState.rebellionValue); 
        }
    }
    public int day
    {
        get => currentState.day;
        set => currentState.day = value;
    }

    public OFFICE_STATE currentOfficeState
    {
        get
        {
            return currentState.officeState; // getter
        }
        set
        {
            currentState.officeState = value;
            onStateChanged?.Invoke(currentState.officeState); // si cambia, setteamos
        }
    }

    // WORKDAY START
    public void startWorkDay()
    {

        currentWorkDay = getCurrentWorkDay();
        S_HUDManager.instance.dayIntro.text = "DAY " + day.ToString();
        isTutorial = isTutorialCheck();
        S_PlayerInputActions.instance.EnablePlayerControls();
        if (!isTutorial)
        {
            GetComponent<S_Tutorial>().disableTutorialGO();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        if (currentWorkDay != null) // if its not null (porfa)
        {
            bookSpawner.GetComponent<S_BookSpawner>().spawnBooks();
        }
        onDayStarted?.Invoke(day);
        updateGauges();

        Player.GetComponent<S_PlayerMovement>().respawnPosition();
    }

    public void startNextDay()
    {
        Debug.Log("starting NEW DAY...");
        dayEnding = false;
        day++;

        // SAVES THE GAME
        SaveSystem.saveGame(currentState);

        startWorkDay();
    }

    private bool isTutorialCheck()
    {
        if (getCurrentWorkDay() == workDayList[0])
        {
            return true;
        }
        return false;
    }
    SO_WorkDay getCurrentWorkDay()
    {
        foreach (SO_WorkDay workday in workDayList)
        {
            if (workday.getDay() == day)
            {
                return workday;
            }
        }
        return null;
    }

    public void finishDay() {
        if (gameOver || dayEnding) return;

        //checkBannedBooksDecision();
        //if (gameOver) return;
        dayEnding = true;
        onDayEnded?.Invoke();
    }

    public void endDayThree()
    {
        if (suspicionValue > rebellionValue) endGame(GAMEOVER_REASON.Arrested);
        else if (rebellionValue == suspicionValue) endGame(GAMEOVER_REASON.Oblivion);
        else endGame(GAMEOVER_REASON.Revolution);
    }
    // DAY END CONDITION
    public bool dayHasToEnd()
    {
        if (gameOver || currentWorkDay == null) return false;
        if (currentWorkDay.booksInWorkDay == null) return false;

        bool anyBook = false;
        foreach (SO_Book book in currentWorkDay.booksInWorkDay)
        {
            if (book == null) return false; // hueco en la lista del inspector
            anyBook = true;

            D_BookDecision decision = S_BookRegistry.instance.getBookDecision(book.ID);

            if (decision == null) return false;
            if (decision.getBookState() == BOOK_STATE.None) return false;
            if (decision.getBookDecisionDate() != day) return false; // decisión de otro día
        }
        return anyBook;
    }

    public void checkBannedBooksDecision()
    {
        List<SO_Book> bannedBooks = currentWorkDay.getBannedBooks();
        foreach(SO_Book book in bannedBooks)
        {
            int auxID = book.ID;
            D_BookDecision auxDecision = S_BookRegistry.instance.getBookDecision(auxID);

            if (auxDecision.getBookState() == BOOK_STATE.Modified)
            {
                //didnt burn the banned books and only modified them - amonestacion!!!
                suspicionValue -= 4;
                // hacer algo por UI
            }
        }
    }

    public enum GAMEOVER_REASON { Arrested, Oblivion, Revolution }

    public void checkConditionOver()
    {
        if (isTutorial || gameOver) return;

        if (suspicionValue >= 100f) endGame(GAMEOVER_REASON.Arrested);
        else if (rebellionValue <= 0f) endGame(GAMEOVER_REASON.Oblivion);
        else if (rebellionValue >= 100f) endGame(GAMEOVER_REASON.Revolution);
    }

    void endGame(GAMEOVER_REASON reason)
    {
        gameOver = true;
        onGameOver?.Invoke(reason);
    }


    public void updateGauges()
    {
        onSuspicionChanged?.Invoke(currentState.suspicionValue);
        onRebellionChanged?.Invoke(currentState.rebellionValue);
    }

    [ContextMenu("Delete Saved Game")]
    private void DeleteSaveMenuOption()
    {
        SaveSystem.deleteSave();
    }

}
