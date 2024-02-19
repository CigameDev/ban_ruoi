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
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        curCD = 0;
        while (curCD < effect.duration)
        {
            
            Debug.Log($"{dmgAmount} {curCD}");
            yield return new WaitForSeconds(1f);
            curCD += 1;
        }
        healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
        DisableVfx(target);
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
    }
}
