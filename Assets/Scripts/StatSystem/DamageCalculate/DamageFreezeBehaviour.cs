using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageFreezeBehaviour : MonoBehaviour, IDamageEffectBehaviour
{
    private float curCD;

    public GameObject prefabVfx;
    public GameObject objectVfx;

    public GameObject prefabUnfozen;
    public GameObject vfxUnfrozen;
    private EffectDamageOverTime _effectDamageOverTime;
    private CharacterStatComponent _source;
    private CharacterStatComponent _target;

    private Coroutine _ieFreeze;
    public void ResetCD(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        if(target.TryGetComponent(out EnemyController enemyController))
        {
            if (enemyController.isBoss) return;
        }
        if (_ieFreeze != null)
        {
            if (_target == target)
            {
                //should wait until finish freeze
                return;
            }
            StopCoroutine(_ieFreeze);
            _ieFreeze = null;
        }
        _effectDamageOverTime = effect;
        _source = source;
        _target = target;
        _ieFreeze = StartCoroutine(DamageOverTime(effect, source, target));
    }

    public void StopBehavior()
    {
        if (_ieFreeze != null)
        {
            StopCoroutine(_ieFreeze);
            _ieFreeze = null;
        }
        DisableVfx(_target);
    }

    private IEnumerator DamageOverTime(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        if (target == null) yield break;
        InvokeActionOnFrozen(source, target);
        ApplyVfx(target);
        var characterStats = target;
        var healthManager = target.GetComponent<HealthManager>();
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        // curCD = 0;
        // while (curCD < effect.duration)
        // {
        //     // Debug.Log($"{dmgAmount} {curCD}");
        //     curCD += Time.fixedDeltaTime;
        // }
        yield return new WaitForSeconds(effect.duration);
        InvokeActionUnFrozen(source, target);
        healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
        DisableVfx(target);
        _ieFreeze = null;
    }

    private void ApplyVfx(CharacterStatComponent target)
    {
        if (prefabVfx == null) return;
        Vector3 offset = Vector3.zero;
        if (target.TryGetComponent(out Collider2D collider))
        {
            offset = collider.offset;
        }
        if (objectVfx == null)
        {
            if (prefabVfx != null) objectVfx = prefabVfx.Spawn(target.transform, target.transform.position + offset);
        }
        else
        {
            objectVfx.gameObject.SetActive(true);
        }
    }

    private void DisableVfx(CharacterStatComponent target)
    {
        if (objectVfx == null) return;
        objectVfx.gameObject.SetActive(false);
        UnFreeze(target);
    }

    void UnFreeze(CharacterStatComponent target)
    {
        if (prefabUnfozen == null) return;
        Vector3 offset = Vector3.zero;
        if (target.TryGetComponent(out Collider2D collider))
        {
            offset = collider.offset;
        }
        if (objectVfx != null)
        {
            objectVfx.gameObject.SetActive(false);
        }
        if (vfxUnfrozen == null)
        {
            if (prefabUnfozen != null) vfxUnfrozen = prefabUnfozen.Spawn(target.transform, target.transform.position + offset);
        }
        else
        {
            vfxUnfrozen.transform.position = target.transform.position + offset;
            vfxUnfrozen.gameObject.SetActive(true);
        }
    }

    private void InvokeActionOnFrozen(CharacterStatComponent source, CharacterStatComponent target)
    {
        if(target.TryGetComponent(out DamageEffectManager dmgEffectManager))
        {
            dmgEffectManager.ActionOnFrozen(source, target.transform.position);
        }
    }

    private void InvokeActionUnFrozen(CharacterStatComponent source, CharacterStatComponent target)
    {
        if (target.TryGetComponent(out DamageEffectManager dmgEffectManager))
        {
            dmgEffectManager.ActionOnUnFrozen(source);
        }
    }
}
