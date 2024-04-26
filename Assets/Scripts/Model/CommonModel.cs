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
    public bool isPause;
}
public enum GameState
{
    Home = 1,
    PrePlay = 5,
    StartPlay = 10,
    StopPlay = 20,
    GameWin = 21,
    GameLose = 22,
    PreWave = 35,
    WaveStart = 40,
    WaveEnd = 45,
    StartLuckyWheel = 50,
    SelectingAbility = 60,
    EndSelectAbility = 65,
    Mothership = 70,
    ReceiveExp = 80
}
