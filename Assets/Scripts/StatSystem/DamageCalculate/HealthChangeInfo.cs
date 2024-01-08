using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct HealthChangeInfo
{
	public Damageable damageable;

	public float oldHealth;

	public float newHealth;

	public IAlignmentProvider damageAlignment;

	public float healthDifference
	{
		get { return newHealth - oldHealth; }
	}

	public float absHealthDifference
	{
		get { return Mathf.Abs(healthDifference); }
	}
}
