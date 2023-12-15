using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class EnemyEliteAtkConfig
{
    public string enemyName;
    [Header("Common")]
    public int bulletNumber;
    public float bulletSpeed;
    public float betweenDelay;
    public GameObject bulletPrefab;
    public int reflectCount;

    [Header("Spread Shot")]
    public float shiftAngle;
    public int wayNumb;

    [Header("Laser Shot")]
    public float laserDuration;

    [Header("Charge")]
    public float speedCharge;
}
