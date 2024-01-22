using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CommonConfigSO", menuName = "Game02/CommonConfigSO")]
public class CommonConfigSO : ScriptableObject
{

    [Header("Khi Player Die giam TimeScale")]
    public float timeScalePlayerDie = 0.5f;

    [Header(" Khoang thoi gian (RealTime) TimeScale bi giam truoc khi tro lai binh thuong")]
    public float timeDelayPlayerDie = 1f;

}

