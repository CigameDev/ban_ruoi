using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSettings", menuName = "Game02/WeaponSettings", order = 3)]

public class WeaponSettings : ScriptableObject
{
    [Header("Missle")]
    public float missleSpeed = 1.5f;

    [Header("Laser")]
    public float laserActiveTime = 0.6f;

    [Header("Blast")]
    public float blastRadius = 1f;

    [Header("Effect Lighting")]
    public int chainLightingNumb = 2;
}
