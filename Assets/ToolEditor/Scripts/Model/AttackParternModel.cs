using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game02ToolEditor
{
    [CreateAssetMenu(fileName = "AttackParternModel", menuName = "Game02ToolEditor/AttackParterns", order = 1)]

    [Serializable]
    public class AttackParternModel : ScriptableObject
    {
        public List<AttackPartern> atkParterns;
    }

    public enum AttackParternName
    {
        Shoot,
        Charge,
        Crash,
        FlyAndShoot
    }
}