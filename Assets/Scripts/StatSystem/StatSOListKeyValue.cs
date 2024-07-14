using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/StatManager/StatsListKeyValue")]
public class StatSOListKeyValue : SerializedScriptableObject
{
    public Dictionary<string, string> optionValues;
}
