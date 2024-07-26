using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;

public class ActionBindDataFromDb : Action
{
    public StatSOListKeyValue options;
    public SharedFloat offtime;
    public SharedFloat shotInterval;
    public SharedFloat numberShot;

    // Start is called before the first frame update
    public override void OnStart()
    {
        if (options.optionValues.ContainsKey("skill_number_shot"))
        {
            var value = float.Parse(options.optionValues["skill_number_shot"]);
            numberShot.SetValue(value);
        }
        if (options.optionValues.ContainsKey("skill_offtime"))
        {
            var value = float.Parse(options.optionValues["skill_offtime"]);
            offtime.SetValue(value);
        }
        if (options.optionValues.ContainsKey("skill_shot_interval"))
        {
            var value = float.Parse(options.optionValues["skill_shot_interval"]);
            shotInterval.SetValue(value);
        }
    }

}
