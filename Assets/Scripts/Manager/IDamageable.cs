using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface IDamageable
{
    int HP { get; set; }

    void TakeDamage(int damage);
}



public interface IBulletTarget
{
    public void OnHit(float power);

    void RegisterOnEndLife(UnityAction<GameObject> action);
    void UnRegisterOnEndLife(UnityAction<GameObject> action);
}

public interface IBulletDealDamage
{
    void HitTarget(IBulletTarget bulletTarget);
    bool IsDmgOnImpact(IBulletTarget bulletTarget);
    void HitTargetBefore(IBulletTarget bulletTarget);
    bool IsCanHit(IBulletTarget damageCollider);
    DamageCalculator.DamageResult VerifyDamage(DamageCalculator.DamageResult damageResult,IBulletTarget bulletTarget);
}