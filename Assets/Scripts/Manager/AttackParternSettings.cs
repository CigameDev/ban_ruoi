using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackParternSettings", menuName = "Game02/AttackParternSettings", order = 2)]
public class AttackParternSettings : ScriptableObject
{
    [Header("Bullet")]
    public int dmgSmall;
    public int dmgMedium;
    public int dmgBig;

    [Header("Normal")]
    public int damage;
    public int dmgLevelUpBonus;
    public float fireRateNormal;
    public float bulletSpeed;
    public float bullsetSize;

    [Header("Spread Partern")]
    public float fireRateSpread = 0.5f;
    public float spreadAngle = 5f;

    [Header("Twist Partern")]
    public float fireRateTwist = 1f;
    
    public float waveRangeSizeLv1 = 50;
    public float waveSpeedLv1 = 5;

    public float waveRangeSizeLv3 = 80;
    public float waveSpeedLv3 = 4;

    public float waveRangeSizeLv7 = 100;
    public float waveSpeedLv7 = 3;

    [Header("Crossing Partern")]
    public float fireRateCrossing = 1f;

    public Vector3 offsetCurveLv1 = new Vector3(-2f, -2f, 0);
    public Vector3 offsetCurveLv4 = new Vector3(-3f, -3f, 0);
    public Vector3 offsetCurveLv7 = new Vector3(-4f, -2f, 0);
}
