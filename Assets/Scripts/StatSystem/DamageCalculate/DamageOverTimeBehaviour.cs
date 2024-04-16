using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageOverTimeBehaviour : MonoBehaviour, IDamageEffectBehaviour
{
    private float curCD;

    public GameObject prefabVfx;
    public GameObject objectVfx;

    public void ResetCD(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        StopCoroutine(DamageOverTime(effect, source, target));
        StartCoroutine(DamageOverTime(effect, source, target));
    }

    private IEnumerator DamageOverTime(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target)
    {
        if (target == null) yield break;
        ApplyVfx(target);
        var characterStats = target;
        var healthManager = target.GetComponent<HealthManager>();
        if(healthManager==null) yield break;
        var dotStatModifier = effect.statModifiers.Find(s => s.statType == StatType.damageOverTime);
        if (dotStatModifier == null)
        {
            DisableVfx();
            yield break;
        }
        var dot = dotStatModifier.Value;
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg * dot;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        curCD = 0;
        while (curCD < effect.duration)
        {
            healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
            // Debug.Log($"{dmgAmount} {curCD}");
            yield return new WaitForSeconds(1f);
            curCD += 1;
        }
        DisableVfx();
    }

    private void ApplyVfx(CharacterStatComponent target)
    {
        if (prefabVfx == null) return;
        if (objectVfx == null)
        {
            if (prefabVfx != null) objectVfx = prefabVfx.Spawn(target.transform, target.transform.position);
        }
        else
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

