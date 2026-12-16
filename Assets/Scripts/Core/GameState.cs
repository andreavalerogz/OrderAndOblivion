using System;

public enum OFFICE_STATE { None, Inspection }

// GAME STATE WHICH WILL BE LOADED TO JSON TO SAVE IT
[Serializable]
public class GameState
{
    public float suspicionValue = 40f;
    public float rebellionValue = 20f;
    public OFFICE_STATE officeState = OFFICE_STATE.None;
    public int day = 1;
}
