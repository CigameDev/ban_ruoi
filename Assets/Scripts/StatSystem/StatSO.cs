using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/StatManager/Stats")]
public class StatSO : SerializedScriptableObject
{
    public string nameCode;
    public SerializableIAlignmentProvider alignment;
    public List<SingleStatData> listStats;
    public List<ScriptableBuff> listBuffs;

    public List<StatModifier> statModifiers = new List<StatModifier>();

    public Dictionary<string, string> optionValues;

    public List<float> hpThresholds;
}
