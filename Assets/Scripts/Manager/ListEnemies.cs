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

[CreateAssetMenu(fileName = "ListEnemies", menuName = "Game02/ListEnemies", order = 1)]
public class ListEnemies : BaseListGameData<EnemyData>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<EnemyData> enemies;


#if UNITY_EDITOR
    protected override List<EnemyData> Data => enemies;

#endif
}