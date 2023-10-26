using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "EnemySettings", menuName = "Game02/Setting", order = 1)]
public class EnemySettings : ScriptableObject
{
    public float gridEnemyWidth;
    public float gridEnemyHeight;
    public Vector2 gridSpacing;


    public float baseHP;
    public float baseDamage;
}
