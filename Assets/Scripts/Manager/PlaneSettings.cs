using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlaneSettings", menuName = "Game02/PlaneSettings", order = 5)]

public class PlaneSettings : ScriptableObject
{
    public float baseCritRate;
    public float baseCritDamageMultiple;
}
