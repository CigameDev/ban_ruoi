using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DamageCollider : MonoBehaviour, IBulletTarget
{
    public HealthManager healthManager;

    public CharacterStatComponent charStats;

    public DamageEffectManager damageEffectManager;

    public ReceiveEffect effectReceiver;

    private void OnEnable()
    {
    }

    private void OnDisable()
    {
        RaiseEndLifeEvent();
    }

    private IBulletDealDamage _bulletDealDamage;

    public void ManualTriggerEnter(Collider2D c)
    {
        OnTriggerEnter2D(c);
    }
    protected void OnTriggerEnter2D(Collider2D c)
    {
        var damager = (IDamager)c.gameObject.GetComponent<IDamager>();
        if (damager == null)
        {
            return;
        }
        Debug.Log($"Bullet OnTriggerEnter2D damage 1 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
        _bulletDealDamage = null;
        // DestroyBullet
        var isBullet = (c.tag.Equals("PlayerBullet") || c.tag.Equals("EnemyBullet"));
        if (isBullet)
        {
            Debug.Log($"Bullet OnTriggerEnter2D damage 2 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
            if (c.TryGetComponent<IBulletDealDamage>(out _bulletDealDamage))
            {
                Debug.Log($"Bullet OnTriggerEnter2D damage 3 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
                if (!_bulletDealDamage.IsCanHit(this))
                {
                    Debug.Log($"Bullet OnTriggerEnter2D damage 4 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
                    // Debug.Log("Single Target Damage Collider Return");
                    return;
                }
                _bulletDealDamage?.HitTargetBefore(this);
            }
        }


        LazyLoad();
        LoadStatComp();
        var otherOwner = damager.GetOwner();
        // Vector3 collisionPosition =  c.transform.position;
        Vector3 collisionPosition = c.ClosestPoint(transform.position);
        var targetAlignmetnProvider = charStats.alignmentProvider;
        if (otherOwner.alignmentProvider == targetAlignmetnProvider) return;
        if (!otherOwner.alignmentProvider.CanHarm(targetAlignmetnProvider)) return;


        var damageResult = DamageCalculator.DamageCalculation(otherOwner, charStats);
        // Debug.Log($"damage deal is {damageResult.damageAmount}");
        if (c.tag.Equals("Blast") || c.tag.Equals("Orbit"))
        {
            var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
            damageResult = DamageCalculator.DamageCalculation(baseWeaponEffect.weaponStats, charStats);
        }

        Debug.Log($"Bullet OnTriggerEnter2D damage 5 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
        // ApplyEffect
        LoadReceiveEffect();
        if (c.gameObject.TryGetComponent<BaseWeaponEffect>(out var effectApply) && effectApply.enabled)
        {
            // var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
            /*if (damageEffectManager != null && damageEffectManager.enabled)
            {
                damageEffectManager.TakeEffect(baseWeaponEffect.weaponEffect, otherOwner, collisionPosition);
            }*/
            
            if (effectReceiver != null && effectApply.effectItem != null)
            {
                effectReceiver.ApplyEffect(effectApply.effectItem, otherOwner);
            }
        }

        
        if (_bulletDealDamage == null || _bulletDealDamage.IsDmgOnImpact(this)) //allow custom deal damage
        {
            healthManager.TakeDamage(damageResult.damageAmount, collisionPosition, otherOwner.alignmentProvider,
                damageResult);
        }

        Debug.Log($"Bullet OnTriggerEnter2D damage 6 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
        if (isBullet)
        {
            Debug.Log($"Bullet OnTriggerEnter2D damage 7 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
            if (_bulletDealDamage != null)
            {
                Debug.Log($"Bullet OnTriggerEnter2D damage 8 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
                _bulletDealDamage?.HitTarget(this);
            }
            else
            {
                Debug.Log($"Bullet OnTriggerEnter2D damage 9 {GetInstanceID()} : {((MonoBehaviour)damager).GetInstanceID()}");
                UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.gameObject);
            }
        }
    }

    /// <summary>
    /// Averages the contacts to get the position.
    /// </summary>
    /// <returns>The average position.</returns>
    /// <param name="contacts">Contacts.</param>
    protected Vector2 ConvertContactsToPosition(ContactPoint2D[] contacts)
    {
        Vector2 output = Vector2.zero;
        int length = contacts.Length;

        if (length == 0)
        {
            return output;
        }

        for (int i = 0; i < length; i++)
        {
            output += contacts[i].point;
        }

        output = output / length;
        return output;
    }

    protected void LazyLoad()
    {
        if (healthManager != null)
        {
            return;
        }

        healthManager = GetComponent<HealthManager>();
    }

    protected void LoadStatComp()
    {
        if (charStats != null && charStats.alignment != null)
        {
            return;
        }

        charStats = GetComponent<CharacterStatComponent>();
    }

    protected void LoadDamageEffect()
    {
        if (damageEffectManager != null) return;
        damageEffectManager = GetComponent<DamageEffectManager>();
    }

    protected void LoadReceiveEffect()
    {
        if (effectReceiver != null) return;
        effectReceiver = GetComponent<ReceiveEffect>();
    }

    public void OnHit(float power)
    {
    }

    private UnityAction<GameObject> _onEndLife;

    private void RaiseEndLifeEvent()
    {
        _onEndLife?.Invoke(gameObject);
        _onEndLife = null;
    }

    public void RegisterOnEndLife(UnityAction<GameObject> action)
    {
        _onEndLife += action;
    }

    public void UnRegisterOnEndLife(UnityAction<GameObject> action)
    {
        _onEndLife -= action;
    }
}