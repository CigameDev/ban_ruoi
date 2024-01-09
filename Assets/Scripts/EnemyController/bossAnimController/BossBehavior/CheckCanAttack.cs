using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCanAttack : Conditional
{
    public DamageEffectManager damageEffectManager;
    public SharedBool canAtk;

    public override TaskStatus OnUpdate()
    {
        if (canAtk.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
