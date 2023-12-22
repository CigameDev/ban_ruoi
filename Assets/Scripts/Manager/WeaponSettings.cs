using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSettings", menuName = "Game02/WeaponSettings", order = 3)]

public class WeaponSettings : ScriptableObject
{
    [Header("Missle")]
    public float missleSpeed = 1.5f;
    public float missleSpeedAfterLock = 1.5f;
    public float missleDmgMultiply = 2.5f;
    public float missileCorrosiveCD = 5f;
    public float missileFrozenCD = 5.1f;
    public float missileRadiationCD = 5.2f;
    public float missileElectricCD = 5.3f;
    public Vector3 missleCurveOffset = new Vector3(-2f, -2f, 0);

    [Header("Laser")]
    public float laserActiveTime = 0.6f;
    public float laserDmgMultiply = 1f;
    public float laserCorrosiveCD = 5f;
    public float laserFrozenCD = 5.1f;
    public float laserRadiationCD = 5.2f;
    public float laserElectricCD = 5.3f;
    public float laserSpacing = 0.5f;

    [Header("Blast")]
    public float blastRadius = 1f;
    public float blastDmgMultiply = 0.5f;

    [Header("Circle")]
    public float circleRadius = 2f;
    public float circleSpeedMultiply = 1.5f;
    public GameObject circlePrefab;
    public float circleDmgMultiply = 0.7f;

    [Header("Effect Lighting")]
    public int chainLightingNumb = 2;
}
