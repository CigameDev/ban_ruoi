using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CommonModel
{
}

[Serializable] 

public enum GameState
{
    StartPlay = 10,
    StopPlay = 20,
    Pause = 30,
    PreWave = 35,
    Wave = 40,
    WaveEnd = 45,
    DoingLuckyWheel = 50,
    SelectingAbility = 60,
    Mothership = 70
}
