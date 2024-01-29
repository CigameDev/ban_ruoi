using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "DropItemsRateByLevel", menuName = "Game02/DropItemsRateByLevel", order = 1)]
public class DropItems_Rate_Level_SO : BaseListGameData<DropItemRateByLevel>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<DropItemRateByLevel> listDropItems;


#if UNITY_EDITOR
    protected override List<DropItemRateByLevel> Data => listDropItems;

#endif
}
