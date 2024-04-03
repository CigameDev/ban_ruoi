using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MoreMountains.Tools;
using SpaceShip.Core;

public class HealthManager : MonoBehaviour
{
	public ImmortalManager immortalManager;
	public FlickerManager flickerManager;
	private bool canTakeDamage = true;
	public bool CanTakeDamage
	{
		get { return canTakeDamage; }
		set { canTakeDamage = value; }
	} 
		

	/// <summary>
	/// The Damageable object
	/// </summary>
	public Damageable configuration;

	/// <summary>
	/// Gets whether this <see cref="HealthManager" /> is dead.
	/// </summary>
	/// <value>True if dead</value>
	public bool isDead
	{
		get { return configuration.isDead; }
	}

	/// <summary>
	/// Occurs when damage is taken
	/// </summary>
	public event Action<DamageCalculator.DamageResult> hit;

	/// <summary>
	/// Event that is fired when this instance is removed, such as when pooled or destroyed
	/// </summary>
	public event Action<HealthManager> removed;

	/// <summary>
	/// Event that is fired when this instance is killed
	/// </summary>
	public event Action<HealthManager> died;

	public event Action<Vector3> hitVisualized;

	/// <summary>
	/// The position of the transform
	/// </summary>
	public virtual Vector3 position
	{
		get { return transform.position; }
	}

	public void Init(CharacterStatComponent characterStats)
    {
		configuration.alignment = characterStats.alignment;
		SetMaxHp(characterStats.GetStatValue(StatType.maxHp));
		configuration.Init();
		configuration.died += OnConfigurationDied;
	}

	public void SetMaxHp(float maxHp)
    {
		configuration.SetMaxHealth(maxHp);
	}

	public float MaxHp => configuration.maxHealth;

	public void ChangeHp(float amountChange)
	{
		var newHealth = Mathf.Min(configuration.currentHealth + amountChange, MaxHp);
		if (newHealth != configuration.currentHealth)
		{
			configuration.SetHealth(newHealth);
		}
	}
	/// <summary>
	/// Takes the damage and also provides a position for the damage being dealt
	/// </summary>
	/// <param name="damageValue">Damage value.</param>
	/// <param name="damagePoint">Damage point.</param>
	/// <param name="alignment">Alignment value</param>
	public virtual void TakeDamage(float damageValue, Vector3 damagePoint, IAlignmentProvider alignment, DamageCalculator.DamageResult damageResult)
	{
		if(immortalManager != null)
		{
			if(immortalManager.notHit || immortalManager.shield)
			{
				return;
			}	
			else if(immortalManager.notHit == false)
			{
				immortalManager.TriggerCountDownNotHit();
				if(flickerManager != null)
				{
					float timeFlicker = immortalManager.CountDownNotHit;
					flickerManager.TriggerFlicker(timeFlicker);
				}	
			}	
		}


		HealthChangeInfo info;
		configuration.TakeDamage(damageValue, alignment, out info);
		hit?.Invoke(damageResult);
		
		MMEventManager.TriggerEvent(DamageSpawnEvent.GetInstance(damagePoint,damageResult));

		if (hitVisualized != null && !damageResult.isDamageOverTime)
        {
			hitVisualized(damagePoint);
        }
	}

	/// <summary>
	/// Kills this damageable
	/// </summary>
	protected virtual void Kill()
	{
		HealthChangeInfo healthChangeInfo;
		configuration.TakeDamage(configuration.currentHealth, null, out healthChangeInfo);
	}


	/// <summary>
	/// Removes this damageable without killing it
	/// </summary>
	public virtual void Remove()
	{
		// Set health to zero so that this behaviour appears to be dead. This will not fire death events
		configuration.SetHealth(0);
		OnRemoved();
	}

	/// <summary>
	/// Fires kill events
	/// </summary>
	void OnDeath()
	{
		if (died != null)
		{
			died(this);
		}
	}

	/// <summary>
	/// Fires the removed event
	/// </summary>
	void OnRemoved()
	{
		if (removed != null)
		{
			removed(this);
		}
	}

	/// <summary>
	/// Event fired when Damageable takes critical damage
	/// </summary>
	void OnConfigurationDied(HealthChangeInfo changeInfo)
	{
		OnDeath();
		Remove();
	}
}

[System.Serializable]
public class DamageSpawnEvent
{
	public Vector3 pos;
	public DamageCalculator.DamageResult damageInfo;
	private DamageSpawnEvent()
	{
		
	}

	private static DamageSpawnEvent _damageSpawnEvent;
	public static DamageSpawnEvent GetInstance(Vector3 positionDmg,DamageCalculator.DamageResult dmgInfo)
	{
		if (_damageSpawnEvent == null)
		{
			_damageSpawnEvent = new DamageSpawnEvent();
		}

		_damageSpawnEvent.damageInfo = dmgInfo;
		_damageSpawnEvent.pos = positionDmg;
		return _damageSpawnEvent;
	}
}