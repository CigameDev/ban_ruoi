using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DamageEffectManager : MonoBehaviour
{
    public ICharacter enemyInterface;

    public GameObject chainLightning;

    public GameObject beenStruck;

    public event Action<CharacterStatComponent> actionOnCorrosive;

    public event Action<CharacterStatComponent> actionEndCorrosive;

    public event Action<CharacterStatComponent> actionOnRadiant;

    public event Action<CharacterStatComponent> actionEndRadiant;

    public event Action<CharacterStatComponent> actionOnFrozen;

    public event Action<CharacterStatComponent> actionOnUnFrozen;

    public event Action<CharacterStatComponent> actionOnDisarm;

    public event Action<CharacterStatComponent> actionRemoveDisarm;

    [HideInInspector] public List<WeaponEffect> currentEffects = new();

    [HideInInspector] public bool isFrozen;

    [HideInInspector] public bool isDisarm;

    // Start is called before the first frame update
    void Start()
    {
        enemyInterface = (ICharacter)GetComponent(typeof(ICharacter));
    }

	public void TakeEffect(WeaponEffect effect, CharacterStatComponent source)
	{

		switch (effect)
		{
			case WeaponEffect.Frozen:
				ActionOnFrozen(source);
				TakeFrozenEffect(source);
				break;
			case WeaponEffect.Corrosive:
				ActionOnCorrosive(source);
				TakeCorrosiveEffect(source);
				break;
			case WeaponEffect.Shock:
                ActionOnShock(source);
				TakeElectricEffect(source);
				break;
			case WeaponEffect.Radiant:
				ActionOnRadiant(source);
				TakeRadiantEffect(source);
				break;
		}
	}

    public virtual void TakeRadiantEffect(CharacterStatComponent source)
    {
        currentEffects.Add(WeaponEffect.Radiant);
        StartCoroutine(DamageOverTime(source, WeaponEffect.Radiant));
    }

    public virtual void TakeCorrosiveEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Corrosive);
        StartCoroutine(DamageOverTime(source, WeaponEffect.Corrosive));
    }

    public virtual void TakeFrozenEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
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

    public void ActionOnCorrosive(CharacterStatComponent source)
    {
        actionOnCorrosive?.Invoke(source);
    }

    public void ActionEndCorrosive(CharacterStatComponent source)
    {
        actionEndCorrosive?.Invoke(source);
    }

    public void ActionOnRadiant(CharacterStatComponent source)
    {
        actionOnRadiant?.Invoke(source);
    }

    public void ActionEndRadiant(CharacterStatComponent source)
    {
        actionEndRadiant?.Invoke(source);
    }

    public void ActionOnFrozen(CharacterStatComponent source)
    {
        actionOnFrozen?.Invoke(source);
    }

    public void ActionOnUnFrozen(CharacterStatComponent source)
    {
        actionOnUnFrozen?.Invoke(source);
    }

    public void ActionOnShock(CharacterStatComponent source)
    {
        actionOnDisarm?.Invoke(source);
    }

    public void ActionOnRemoveDisarm(CharacterStatComponent source)
    {
        actionRemoveDisarm?.Invoke(source);
    }

    private IEnumerator DamageOverTime(CharacterStatComponent source, WeaponEffect weaponEffect)
    {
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
