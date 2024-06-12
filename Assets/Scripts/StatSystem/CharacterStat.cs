using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
		var distinctPriorities = listFlat.Concat(listPercentAdd).Concat(listPercentMul).Concat(listFixed).Select(modifier => modifier.priority).Distinct().OrderBy(x => x).ToList();

		float finalValue = baseValue;
		foreach (var d in distinctPriorities)
		{
			var fixedMod = listFixed.LastOrDefault(x => x.priority == d);
			if (fixedMod!=null)
			{
				finalValue = fixedMod.Value;
				continue;
			}
			
			var flatValue = finalValue;
			var lstFlats = listFlat.Where(x => x.priority == d);
			foreach (StatModifier flatMod in lstFlats)
			{
				flatValue += flatMod.Value;
			}

			var modifiers = 1f;
			var lstPerAdd = listPercentAdd.Where(x => x.priority == d);
			foreach (var mod in lstPerAdd)
			{
				modifiers += mod.Value;
			}
			modifiers = modifiers == 0 ? 1f : modifiers;
			
			
			var multipliers = 1f;
			var lstPerMulti = listPercentMul.Where(x => x.priority == d);
			foreach (var mul in lstPerMulti)
			{
				multipliers *= mul.Value;
			}
			multipliers = multipliers == 0 ? 1f : multipliers;
			
			finalValue = flatValue * modifiers * multipliers;
		}
		
		var roundedValue = (float)Math.Round(finalValue, 4);
		if (maxValue != 0)
		{
			return Math.Min(roundedValue, maxValue);
		}
		
		return (float)Math.Round(finalValue, 4);
	}
}
