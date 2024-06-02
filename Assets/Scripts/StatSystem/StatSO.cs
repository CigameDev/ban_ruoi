using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/StatManager/Stats")]
public class StatSO : ScriptableObject
{
    public string nameCode;
    public SerializableIAlignmentProvider alignment;
    public List<SingleStatData> listStats;
    public List<ScriptableBuff> listBuffs;

    public List<StatModifier> statModifiers = new List<StatModifier>();
}
