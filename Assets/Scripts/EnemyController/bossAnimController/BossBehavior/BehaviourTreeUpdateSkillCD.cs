using BehaviorDesigner.Runtime;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourTreeUpdateSkillCD : BehaviorTreeUpdateFloatShareVar
{
    public float timeCD;
    public StatSOListKeyValue skillOptionData;
    public string optionKey = "skill_cd";
    public void UpdateFloatCD()
    {
        var fVariable = (SharedFloat)Tree.GetVariable(varName);
        if (skillOptionData.optionValues.ContainsKey(optionKey))
        {
            timeCD = skillOptionData.GetFloatValue(optionKey);
        }
        if (fVariable != null && fVariable.Value >= timeCD)
        {
            fVariable.SetValue(timeCD);
        }
    }
}
