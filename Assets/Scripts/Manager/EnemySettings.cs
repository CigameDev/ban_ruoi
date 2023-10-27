using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "EnemySettings", menuName = "Game02/EnemySettings", order = 1)]
public class EnemySettings : ScriptableObject
{
    [Header("Grid Enemy")]
    public float gridEnemyWidth;
    public float gridEnemyHeight;
    public Vector2 gridSpacing;

    [Header("Stats")]
    public float baseHP;
    public float baseDamage;
}
