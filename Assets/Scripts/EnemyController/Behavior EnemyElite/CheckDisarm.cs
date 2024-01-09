using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckDisarm : Conditional
{
    public DamageEffectManager damageEffectManager;
    public SharedBool canAtk;

    public override void OnAwake()
    {
        if (damageEffectManager == null)
        {
            damageEffectManager = GetComponent<DamageEffectManager>();
        }
    }

    public override void OnStart()
    {
        if (damageEffectManager != null && damageEffectManager.isDisarm)
        {
            canAtk.SetValue(false);
        }
        else
        {
            canAtk.SetValue(true);
        }
    }

    public override TaskStatus OnUpdate()
    {
        if (canAtk.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
