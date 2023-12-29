using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlaneSettings", menuName = "Game02/PlaneSettings", order = 5)]

public class PlaneSettings : ScriptableObject
{
    public StatSO stats;
    public float baseDamage = 1f;
    public float dmgMultiply;
    public float baseHP = 10f;
    public float baseCritRate;
    public float baseCritDamageMultiple;
    public float crashDamage = 10f;
}
