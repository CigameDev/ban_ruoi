using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DamageEffectManager : MonoBehaviour
{

    public event Action<CharacterStatComponent> actionOnCorrosive;

    public event Action<CharacterStatComponent> actionEndCorrosive;

    public event Action<CharacterStatComponent> actionOnRadiant;

    public event Action<CharacterStatComponent> actionEndRadiant;

    public event Action<CharacterStatComponent> actionOnFrozen;

    public event Action<CharacterStatComponent> actionOnUnFrozen;

    public GameObject chainLightning;

    public GameObject beenStruck;

    [HideInInspector] public List<WeaponEffect> currentEffects = new();

    [HideInInspector] public bool isFrozen;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
    }

    public virtual void TakeCorrosiveEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Corrosive);
    }

    public virtual void TakeFrozenEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Frozen);
        var time = 1f;
        isFrozen = true;
        StartCoroutine(UnFreezeCo(time, source));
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
        DamageAfterFreeze(source);
    }

    protected virtual void DamageAfterFreeze(CharacterStatComponent source) {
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
}
