using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MB007ReceiveOptions : MonoBehaviour
{
    public List<string> keys;
    public StatSOListKeyValue options;
    public Transform modelTransform;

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
                break;
            case "Size":
                modelTransform.localScale *= float.Parse(value);
                break;
        }
    }
}
