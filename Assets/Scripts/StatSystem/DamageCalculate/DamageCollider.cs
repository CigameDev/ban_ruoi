using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sisus.ComponentNames;
using UnityEngine;
using UnityEngine.Events;

public class DamageCollider : MonoBehaviour, IBulletTarget, IArea
{
    public HealthManager healthManager;

    public CharacterStatComponent charStats;

    public DamageEffectManager damageEffectManager;

    public ReceiveEffect effectReceiver;

    private IArea _area;

    public bool multiCollider;
    public Collider2D checkCollider;

    private void Awake()
    {
        _area = GetComponent<IArea>();
        if (!multiCollider)
        {
            checkCollider = GetComponent<Collider2D>();
        }
    }

    private void OnEnable()
    {
        _memoryDamage.Clear();
    }

    private void OnDisable()
    {
        RaiseEndLifeEvent();
    }

    private IBulletDealDamage _bulletDealDamage;

    private bool _ignoreContact = false;

    public void ManualTriggerEnter(Collider2D c, bool touchRequire = true)
    {
        if (!touchRequire)
        {
            _ignoreContact = true;
        }

        OnTriggerEnter2D(c);
    }

    private Dictionary<Collider2D, float> _memoryDamage = new();
    protected void OnTriggerEnter2D(Collider2D c)
    {
        if (_ignoreContact)
        {
            _ignoreContact = false;
        }
        else if (!multiCollider && checkCollider != null && !c.IsTouching(checkCollider))
        {
            return;
        }

        var damager = (IDamager)c.gameObject.GetComponent<IDamager>();
        if (damager == null)
        {
            return;
        }

        _bulletDealDamage = null;
        // DestroyBullet
        var isBullet = (c.tag.Equals("PlayerBullet") || c.tag.Equals("EnemyBullet"));
        if (isBullet)
        {
            if (c.TryGetComponent<IBulletDealDamage>(out _bulletDealDamage))
            {
                if (!_bulletDealDamage.IsCanHit(this))
                {
                    // Debug.Log("Single Target Damage Collider Return");
                    return;
                }
            }
        }


        LazyLoad();
        LoadStatComp();
        var otherOwner = damager.GetOwner();
        // Vector3 collisionPosition =  c.transform.position;
        Vector3 collisionPosition =
            _area != null ? c.ClosestPoint(_area.GetCenter()) : c.ClosestPoint(transform.position);

        // Debug.DrawLine(transform.position,(Vector2)transform.position+Vector2.right,Color.red,1f);
        // Debug.DrawLine(transform.position,collisionPosition,Color.green,1f);
        // Debug.DrawLine(collisionPosition,(Vector2)collisionPosition+Vector2.left,Color.red,1f);
        var targetAlignmetnProvider = charStats.alignmentProvider;
        if (otherOwner == null || otherOwner.alignmentProvider == targetAlignmetnProvider) return;
        if (!otherOwner.alignmentProvider.CanHarm(targetAlignmetnProvider)) return;

        
        if (_memoryDamage.Keys.Contains(c))
        {
            Debug.Log($"Same Collider Deal Damage {(Time.time - _memoryDamage[c])}");
            if (Time.time - _memoryDamage[c] <= 0.1f)
            {
                return;
            }

            _memoryDamage[c] = Time.time;
        }
        else
        {
            _memoryDamage.Add(c,Time.time);
        }

        _bulletDealDamage?.HitTargetBefore(this);
        

        var damageResult = DamageCalculator.DamageCalculation(otherOwner, charStats);
        Debug.Log($"damage deal is {damageResult.damageAmount} {c.gameObject.name} {((MonoBehaviour)_bulletDealDamage).GetInstanceID()} To {gameObject.name}");
        if (c.tag.Equals("Blast") || c.tag.Equals("Orbit"))
        {
            var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
            damageResult = DamageCalculator.DamageCalculation(baseWeaponEffect.weaponStats, charStats);
        }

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

        if (isBullet)
        {
            if (_bulletDealDamage != null)
            {
                _bulletDealDamage?.HitTarget(this);
            }
            else
            {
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

    #region region implement IArea

    public Vector3 GetRadius()
    {
        return GetCollider().bounds.size;
    }

    public Vector3 GetCenter()
    {
        return transform.position;
    }

    private Collider2D _planeCollider;

    public Collider2D PlaneCollider
    {
        get
        {
            if (_planeCollider == null)
            {
                _planeCollider = GetComponentInChildren<Collider2D>();
            }

            return _planeCollider;
        }
    }

    public Collider2D GetCollider()
    {
        return PlaneCollider;
    }

    #endregion
}