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

    [Header("Idle Moving")]
    public float minOffsetHorizontal;
    public float maxOffsetHorizontal;
    public float horizontalMoveDuration = 1f;

    public float moveOffsetVertical;
    public float minMoveDuration;
    public float maxMoveDuration;

    [Header("Stats")]
    public float baseHP;
    public float baseDamage;
    public float reInforcementTime = 1f;
}
