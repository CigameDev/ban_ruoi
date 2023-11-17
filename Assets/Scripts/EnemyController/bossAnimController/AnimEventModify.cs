using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnimEventModify", menuName = "Game02/AnimEventModify", order = 2)]

public class AnimEventModify : ScriptableObject
{
    public List<AnimEventModifyData> modifiers;
}
