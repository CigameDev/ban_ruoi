using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StatModifier
{
	public StatType statType;
	public float Value;
	public StatModType Type;
	public object Source;

	public StatModifier(float value, StatModType type, StatType sType, object source)
	{
		Value = value;
		Type = type;
		Source = source;
		statType = sType;
	}

	public StatModifier Clone()
	{
		return new StatModifier(Value,Type,statType,null);
	}
}

public enum StatModType
{
	Flat = 100,
	PercentAdd = 200,
	PercentMult = 300,
	Fixed = 400,
}