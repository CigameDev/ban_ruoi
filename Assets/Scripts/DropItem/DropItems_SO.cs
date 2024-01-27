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

[CreateAssetMenu(fileName = "DropItemsList", menuName = "Game02/DropItems", order = 1)]
public class DropItems_SO : BaseListGameData<DropItem>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<DropItem> listDropItems;


#if UNITY_EDITOR
    protected override List<DropItem> Data => listDropItems;

#endif
}
