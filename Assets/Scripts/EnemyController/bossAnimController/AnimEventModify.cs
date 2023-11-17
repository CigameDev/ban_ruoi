using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimEventModify", menuName = "Game02/AnimEventModify", order = 2)]

public class AnimEventModify : ScriptableObject
{
    public string animationName;
    public string eventName;
    public int key;
    [Range(0,1)]
    public float fireAt;
}
