using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public class StatModifier
{
	[HideLabel][HorizontalGroup("Row")]
	public StatType statType;
	[HorizontalGroup("Row",Width = 100)][LabelWidth(50)]
	public float Value;
	[HideLabel][HorizontalGroup("Row")]
	public StatModType Type;
	[HorizontalGroup("Row",Width = 100)][LabelWidth(50)]
	public int priority;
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