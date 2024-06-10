using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

[Serializable]
public class CharacterStat
{
	public float baseValue;
	public float baseModifier = 1f;
	public float baseMultiplier = 1f;
	public float maxValue;

	protected bool isDirty = true;
	protected float lastBaseValue;

	protected float _value;
	public virtual float Value
	{
		get
		{
			if (isDirty || lastBaseValue != baseValue)
			{
				lastBaseValue = baseValue;
				_value = CalculateFinalValue();
				isDirty = false;
			}
			return _value;
		}
	}

	private List<StatModifier> listFlat = new();
	private List<StatModifier> listPercentAdd = new();
	private List<StatModifier> listPercentMul = new();
	private List<StatModifier> listFixed = new();

	protected readonly List<StatModifier> statModifiers;
	public readonly ReadOnlyCollection<StatModifier> StatModifiers;

	public CharacterStat()
	{
		statModifiers = new List<StatModifier>();
		StatModifiers = statModifiers.AsReadOnly();
	}

	public CharacterStat(float baseValue) : this()
	{
		this.baseValue = baseValue;
	}

	public virtual void AddModifier(StatModifier mod)
	{
		isDirty = true;
		statModifiers.Add(mod);
        switch (mod.Type)
        {
			case StatModType.Flat:
				listFlat.Add(mod);
				break;
			case StatModType.PercentAdd:
				listPercentAdd.Add(mod);
				break;
			case StatModType.PercentMult:
				listPercentMul.Add(mod);
				break;
			case StatModType.Fixed:
				listFixed.Add(mod);
				break;
		}
	}

	public virtual void AddModifiers(IEnumerable<StatModifier> mods)
	{
		if (mods == null) return;
		isDirty = true;
		foreach (var mod in mods)
		{
			if (mod != null)
				AddModifier(mod);
		}
	}
	public virtual bool RemoveModifier(StatModifier mod)
	{
        if (listFlat.Contains(mod))
        {
			listFlat.Remove(mod);
        }
		if (listPercentAdd.Contains(mod))
		{
			listPercentAdd.Remove(mod);
		}
		if (listPercentMul.Contains(mod))
		{
			listPercentMul.Remove(mod);
		}
		if (listFixed.Contains(mod))
		{
			listFixed.Remove(mod);
		}
		if (statModifiers.Remove(mod))
		{
			isDirty = true;
			return true;
		}
		return false;
	}

	public virtual bool RemoveAllModifiersFromSource(object source)
	{
		int numRemovals = statModifiers.RemoveAll(mod => mod.Source == source);

		if (numRemovals > 0)
		{
			isDirty = true;
			return true;
		}
		return false;
	}

	public virtual void ClearAllModifiers()
    {
		statModifiers.Clear();
		listFlat.Clear();
		listPercentAdd.Clear();
		listPercentMul.Clear();
		listFixed.Clear();
    }

	protected virtual float CalculateFinalValue()
	{
		if (listFixed.Count > 0)
		{
			return listFixed[^1].Value;
		}
		var flatValue = baseValue;
		foreach (StatModifier flatMod in listFlat)
        {
			flatValue += flatMod.Value;
		}

		var modifiers = 1f;
		foreach (var mod in listPercentAdd)
        {
			modifiers += mod.Value;
		}
		modifiers = modifiers == 0 ? 1f : modifiers;
		var multipliers = 1f;
		foreach (var mul in listPercentMul)
        {
			multipliers *= mul.Value;
		}
		multipliers = multipliers == 0 ? 1f : multipliers;
		var finalValue = flatValue * modifiers * multipliers;
		var roundedValue = (float)Math.Round(finalValue, 4);
		if (maxValue != 0)
        {
			return Math.Min(roundedValue, maxValue);
        }
		return (float)Math.Round(finalValue, 4);
	}
}
