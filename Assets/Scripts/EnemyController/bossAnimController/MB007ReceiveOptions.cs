using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MB007ReceiveOptions : MonoBehaviour
{
    public List<string> keys;
    public StatSOListKeyValue options;
    public Transform modelTransform;
    public BehaviorTree BHTree;
    public string floatMoveSpeed;
    public string floatSkillCD;

    void Start()
    {
        foreach (string key in keys)
        {
            ApplyOption(key);
        }
        
    }

    private void ApplyOption(string key)
    {
        var value = options.optionValues[key];
        var action = key.Split("_")[1];
        switch (action)
        {
            case "MoveSpeed":
                var sharedMoveSpeed = (SharedFloat)BHTree.GetVariable(floatMoveSpeed);
                if (sharedMoveSpeed != null)
                {
                    sharedMoveSpeed.SetValue(value);
                }
                break;
            case "Size":
                modelTransform.localScale *= float.Parse(value);
                break;
            case "SkillCD":
                var sharedSkillCD = (SharedFloat)BHTree.GetVariable(floatSkillCD);
                if (sharedSkillCD != null)
                {
                    sharedSkillCD.SetValue(value);
                }
                break;
        }
    }
}
