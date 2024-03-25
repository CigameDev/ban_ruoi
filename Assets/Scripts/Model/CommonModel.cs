using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CommonModel
{
}

[Serializable] 
public class GameStateModel
{
    public GameState prevState;
    public GameState curState;
}
public enum GameState
{
    Home = 1,
    PrePlay = 5,
    StartPlay = 10,
    StopPlay = 20,
    Pause = 30,
    PreWave = 35,
    WaveStart = 40,
    WaveEnd = 45,
    StartLuckyWheel = 50,
    SelectingAbility = 60,
    Mothership = 70
}
