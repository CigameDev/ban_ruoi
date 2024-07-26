using BehaviorDesigner.Runtime;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourTreeUpdateSkillCD : BehaviorTreeUpdateFloatShareVar
{
    public float timeCD;
    public void UpdateFloatCD(string variableName)
    {
        var fVariable = (SharedFloat)Tree.GetVariable(variableName);
        if(fVariable != null)
        {
            fVariable.SetValue(timeCD);
        }
    }
}
