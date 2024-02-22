using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DamageEffectManager : MonoBehaviour
{
    public ICharacter enemyInterface;

    public GameObject chainLightning;

    public GameObject beenStruck;

    public event Action<CharacterStatComponent, Vector3> actionOnCorrosive;

    public event Action<CharacterStatComponent> actionEndCorrosive;

    public event Action<CharacterStatComponent, Vector3> actionOnRadiant;

    public event Action<CharacterStatComponent> actionEndRadiant;

    public event Action<CharacterStatComponent, Vector3> actionOnFrozen;

    public event Action<CharacterStatComponent> actionOnUnFrozen;

    public event Action<CharacterStatComponent, Vector3> actionOnDisarm;

    public event Action<CharacterStatComponent> actionRemoveDisarm;

    [HideInInspector] public List<WeaponEffect> currentEffects = new();

    [HideInInspector] public bool isFrozen;

    [HideInInspector] public bool isDisarm;

    // Start is called before the first frame update
    void Start()
    {
        enemyInterface = (ICharacter)GetComponent(typeof(ICharacter));
    }

	public void TakeEffect(WeaponEffect effect, CharacterStatComponent source, Vector3 pos)
	{

		switch (effect)
		{
			case WeaponEffect.Frozen:
				ActionOnFrozen(source, pos);
				TakeFrozenEffect(source);
				break;
			case WeaponEffect.Corrosive:
				ActionOnCorrosive(source, pos);
				TakeCorrosiveEffect(source);
				break;
			case WeaponEffect.Shock:
                ActionOnShock(source, pos);
				TakeElectricEffect(source);
				break;
			case WeaponEffect.Radiant:
				ActionOnRadiant(source, pos);
				TakeRadiantEffect(source);
				break;
		}
	}

    public virtual void TakeRadiantEffect(CharacterStatComponent source)
    {
        currentEffects.Add(WeaponEffect.Radiant);
        //StartCoroutine(DamageOverTime(source, WeaponEffect.Radiant));
    }

    public virtual void TakeCorrosiveEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Corrosive);
        //StartCoroutine(DamageOverTime(source, WeaponEffect.Corrosive));
    }

    public virtual void TakeFrozenEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        if (enemyInterface == null) return;
        currentEffects.Add(WeaponEffect.Frozen);
        var characterStats = enemyInterface.GetCharacterStats();
        var time = characterStats.GetStatValue(StatType.freezeTime);
        isFrozen = true;
        if(time > 0)StartCoroutine(UnFreezeCo(time, source));
    }

    IEnumerator UnFreezeCo(float time, CharacterStatComponent source)
    {
        if (!gameObject.activeSelf)
        {
            UnFreeze(source);

            yield break;
        }
        //AnimSetBool("isFreezing", true);
        if (!isFrozen)
            yield break;

        yield return new WaitForSeconds(time);
        UnFreeze(source);
    }

    void UnFreeze(CharacterStatComponent source)
    {
        if (!isFrozen)
            return;
        isFrozen = false;
        var effectIndex = currentEffects.FindIndex(e => e == WeaponEffect.Frozen);
        if (effectIndex >= -1) currentEffects.RemoveAt(effectIndex);
        //AnimSetBool("isFreezing", false);
        ActionOnUnFrozen(source);
    }

    public void TakeElectricEffect(CharacterStatComponent source)
    {
        if (enemyInterface == null) return;
        if (beenStruck != null)
        {
            Instantiate(beenStruck, transform);
        }
        if (chainLightning != null)
        {
            var lightningObj = Instantiate(chainLightning, transform.position, Quaternion.identity);
            if (lightningObj.TryGetComponent(out ChainLightning chainLightningComp))
            {
                chainLightningComp.source = source;
            }
        }
        currentEffects.Add(WeaponEffect.Shock);
        
        var characterStats = enemyInterface.GetCharacterStats();
        var time = characterStats.GetStatValue(StatType.disarmTime);
        isDisarm = true;
        if(time > 0) StartCoroutine(RemoveDisarmCo(time, source));
    }

    IEnumerator RemoveDisarmCo(float time, CharacterStatComponent source)
    {
        if (!gameObject.activeSelf)
        {
            RemoveDisarm(source);

            yield break;
        }
        //AnimSetBool("isFreezing", true);
        if (!isDisarm)
            yield break;

        yield return new WaitForSeconds(time);
        RemoveDisarm(source);
    }

    void RemoveDisarm(CharacterStatComponent source)
    {
        if (!isDisarm)
            return;
        isDisarm = false;
        var effectIndex = currentEffects.FindIndex(e => e == WeaponEffect.Shock);
        if (effectIndex >= -1) currentEffects.RemoveAt(effectIndex);
        ActionOnRemoveDisarm(source);
    }

    public void ResetAllEffect()
    {
        currentEffects.Clear();
        isFrozen = false;
    }

    public void ActionOnCorrosive(CharacterStatComponent source, Vector3 pos)
    {
        actionOnCorrosive?.Invoke(source, pos);
    }

    public void ActionEndCorrosive(CharacterStatComponent source)
    {
        actionEndCorrosive?.Invoke(source);
    }

    public void ActionOnRadiant(CharacterStatComponent source, Vector3 pos)
    {
        actionOnRadiant?.Invoke(source, pos);
    }

    public void ActionEndRadiant(CharacterStatComponent source)
    {
        actionEndRadiant?.Invoke(source);
    }

    public void ActionOnFrozen(CharacterStatComponent source, Vector3 pos)
    {
        actionOnFrozen?.Invoke(source, pos);
    }

    public void ActionOnUnFrozen(CharacterStatComponent source)
    {
        actionOnUnFrozen?.Invoke(source);
    }

    public void ActionOnShock(CharacterStatComponent source, Vector3 pos)
    {
        actionOnDisarm?.Invoke(source, pos);
    }

    public void ActionOnRemoveDisarm(CharacterStatComponent source)
    {
        actionRemoveDisarm?.Invoke(source);
    }

    private IEnumerator DamageOverTime(CharacterStatComponent source, WeaponEffect weaponEffect)
    {
        if (enemyInterface == null) yield break;
        var characterStats = enemyInterface.GetCharacterStats();
        var healthManager = enemyInterface.GetHealthManager();
        var dot = characterStats.GetStatValue(StatType.damageOverTime);
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg * dot;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        while (dot > 0)
        {
            healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
            dot = characterStats.GetStatValue(StatType.damageOverTime);
            yield return new WaitForSeconds(1f);
        }
        switch (weaponEffect)
        {
            case WeaponEffect.Radiant:
                ActionEndRadiant(source);
                break;
            case WeaponEffect.Corrosive:
                ActionEndCorrosive(source);
                break;
        }

    }
}
