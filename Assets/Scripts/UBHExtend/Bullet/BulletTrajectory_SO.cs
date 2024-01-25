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

[CreateAssetMenu(fileName = "ListBulletTrajectory", menuName = "Game02/ListBulletTrajectory", order = 1)]
public class BulletTrajectory_SO : BaseListGameData<BulletTrajectory>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<BulletTrajectory> listTrajectories;


#if UNITY_EDITOR
    protected override List<BulletTrajectory> Data => listTrajectories;

#endif
}
