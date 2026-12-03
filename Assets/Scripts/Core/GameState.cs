using System;

// GAME STATE WHICH WILL BE LOADED TO JSON TO SAVE IT
[Serializable]
public class GameState
{
    public float suspicionValue = 0f;
    public float rebellionValue = 0f;
    public int day = 1;
}
