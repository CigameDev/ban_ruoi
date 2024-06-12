using System;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class DamageOverTimeBehaviour : MonoBehaviour, IDamageEffectBehaviour
{
    private float curCD;

    public GameObject prefabVfx;
    public GameObject objectVfx;
    private EffectDamageOverTime _effectDamageOverTime;
    private CharacterStatComponent _source;
    private CharacterStatComponent _target;

    private Coroutine _ieDot;
    private List<StatModifier> _statModifiers = new ();
    public void ResetCD(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        if (_ieDot != null)
        {
            if (_target == target)
            {
                //should extends cooldown not reset
                curCD = 0f;
                return;
            }
            StopCoroutine(_ieDot);
            _ieDot = null;
            RemoveBuff(_target);
        }
        _effectDamageOverTime = effect;
        _source = source;
        _target = target;
        _ieDot = StartCoroutine(DamageOverTime(effect, source, target));
    }

    public void StopBehavior()
    {
        if (_ieDot != null)
        {
            StopCoroutine(_ieDot);
            _ieDot = null;
        }
        DisableVfx();
    }

    private IEnumerator DamageOverTime(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        if (target == null)
        {
            yield break;
        }

        var dmgTime = Mathf.Max(0.5f, effect.damageTime);
        var countTimeDealDmg = 0f;
        var updateWait = new WaitForFixedUpdate();
        ApplyVfx(target);
        var characterStats = target;
        var healthManager = target.GetComponent<HealthManager>();
        if(healthManager==null) yield break;
        var dotStatModifier = effect.statModifiers.Find(s => s.statType == StatType.damageOverTime);
        float dot = 0f;
        if (dotStatModifier != null)
        {
            dot = dotStatModifier.Value;
            // DisableVfx();
            // yield break;
        }

        foreach (var stats in effect.statModifiers.Where(x=> x.statType!=StatType.damageOverTime))
        {
            var clone = stats.Clone();
            _statModifiers.Add(clone);
            target.AddStatModified(clone);
        }
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg * dot;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        curCD = 0;
        while (curCD < effect.duration)
        {
            yield return updateWait;
            curCD += Time.fixedDeltaTime;
            countTimeDealDmg += Time.fixedDeltaTime;
            if (countTimeDealDmg >= dmgTime)
            {
                // Debug.Log($"Damage Dot {healthManager.GetInstanceID()} {countTimeDealDmg} {curCD}");
                healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
                countTimeDealDmg = 0f;
            }
        }

        RemoveBuff(target);
        
        DisableVfx();
        _ieDot = null;
    }

    private void RemoveBuff(CharacterStatComponent target)
    {
        for (int i = _statModifiers.Count - 1; i >= 0; i--)
        {
            target.RemoveStatModified(_statModifiers[i]);
        }
        _statModifiers.Clear();
    }

    private void ApplyVfx(CharacterStatComponent target)
    {
        if (prefabVfx == null) return;
        if (objectVfx == null)
        {
            if (prefabVfx != null) objectVfx = prefabVfx.Spawn(target.transform, target.transform.position);
        }
        else if(!objectVfx.activeSelf)
        {
            objectVfx.gameObject.SetActive(true);
        }
    }

    private void DisableVfx()
    {
        if (objectVfx == null) return;
        objectVfx.gameObject.SetActive(false);
    }
}

