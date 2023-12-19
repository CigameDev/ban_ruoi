using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "EliteAtkConfig", menuName = "Game02/EliteAtkConfig", order = 10)]
public class EliteAtkConfig : ScriptableObject
{
    public List<EnemyEliteAtkConfig> listEliteAtk;
}
