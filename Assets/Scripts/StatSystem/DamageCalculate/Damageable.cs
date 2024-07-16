using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

[Serializable]
public class Damageable
{
	/// <summary>
	/// The max health of this instance
	/// </summary>
	public float maxHealth;

	public float startingHealth;

	/// <summary>
	/// The alignment of the damager
	/// </summary>
	public SerializableIAlignmentProvider alignment;

	/// <summary>
	/// Gets the current health.
	/// </summary>
	[SerializeField] public float currentHealth;

	/// <summary>
	/// Gets the list HP threshold.
	/// </summary>
	[SerializeField] public List<float> listHPThreshold;
	private int thresholdIndex = 0;
	/// <summary>
	/// Gets the normalised health.
	/// </summary>
	public float normalisedHealth
	{
		get
		{
			if (Math.Abs(maxHealth) <= Mathf.Epsilon)
			{
				Debug.LogError("Max Health is 0");
				maxHealth = 1f;
			}
			return currentHealth / maxHealth;
		}
	}

	/// <summary>
	/// Gets the <see cref="IAlignmentProvider"/> of this instance
	/// </summary>
	public IAlignmentProvider alignmentProvider
	{
		get
		{
			return alignment != null ? alignment.GetInterface() : null;
		}
	}

	/// <summary>
	/// Gets whether this instance is dead.
	/// </summary>
	public bool isDead
	{
		get { return currentHealth <= 0f; }
	}

	/// <summary>
	/// Gets whether this instance is at max health.
	/// </summary>
	public bool isAtMaxHealth
	{
		get { return Mathf.Approximately(currentHealth, maxHealth); }
	}

	// events
	public event Action reachedMaxHealth;

	public event Action<HealthChangeInfo> damaged, healed, died, healthChanged;

	public event Action<float> reachedThreshold;
	/// <summary>
	/// Init this instance
	/// </summary>
	public virtual void Init()
	{
		currentHealth = startingHealth;
	}

	/// <summary>
	/// Sets the max health and starting health to the same value
	/// </summary>
	public void SetMaxHealth(float health)
	{
		if (health <= 0)
		{
			return;
		}
		maxHealth = startingHealth = health;
	}

	/// <summary>
	/// Sets the max health and starting health separately
	/// </summary>
	public void SetMaxHealth(float health, float startingHealth)
	{
		if (health <= 0)
		{
			return;
		}
		maxHealth = health;
		this.startingHealth = startingHealth;
	}

	/// <summary>
	/// Sets this instance's health directly.
	/// </summary>
	/// <param name="health">
	/// The value to set <see cref="currentHealth"/> to
	/// </param>
	public void SetHealth(float health)
	{
		var info = new HealthChangeInfo
		{
			damageable = this,
			newHealth = health,
			oldHealth = currentHealth
		};

		currentHealth = health;

		if (healthChanged != null)
		{
			healthChanged(info);
		}
	}

	/// <summary>
	/// Use the alignment to see if taking damage is a valid action
	/// </summary>
	/// <param name="damage">
	/// The damage to take
	/// </param>
	/// <param name="damageAlignment">
	/// The alignment of the other combatant
	/// </param>
	/// <param name="output">
	/// The output data if there is damage taken
	/// </param>
	/// <returns>
	/// <value>true if this instance took damage</value>
	/// <value>false if this instance was already dead, or the alignment did not allow the damage</value>
	/// </returns>
	public bool TakeDamage(float damage, IAlignmentProvider damageAlignment, out HealthChangeInfo output)
	{
		output = new HealthChangeInfo
		{
			damageAlignment = damageAlignment,
			damageable = this,
			newHealth = currentHealth,
			oldHealth = currentHealth
		};

		bool canDamage = damageAlignment == null || alignmentProvider == null ||
						 damageAlignment.CanHarm(alignmentProvider);

		if (isDead || !canDamage)
		{
			return false;
		}

		damage = CalculateDamageByHPThreshold(damage);

		ChangeHealth(-damage, output);
		SafelyDoAction(damaged, output);
		if (isDead)
		{
			SafelyDoAction(died, output);
		}
		return true;
	}

	private float CalculateDamageByHPThreshold(float damage)
    {
		if (listHPThreshold == null || listHPThreshold.Count == 0) return damage;
		float dmg = damage;
		List<float> orderList = listHPThreshold.OrderByDescending(f => f).ToList();
		float thresholdHP = 1f;
		if (thresholdIndex >= orderList.Count) return dmg; 
		thresholdHP = maxHealth * orderList[thresholdIndex];
		if (currentHealth - damage <= thresholdHP)
        {
			dmg = currentHealth - thresholdHP;
			SafelyDoAction(reachedThreshold, orderList[thresholdIndex]);
			thresholdIndex++;
		}
		return dmg;
    }

	/// <summary>
	/// Logic for increasing the health.
	/// </summary>
	/// <param name="health">Health.</param>
	public HealthChangeInfo IncreaseHealth(float health)
	{
		var info = new HealthChangeInfo { damageable = this };
		ChangeHealth(health, info);
		SafelyDoAction(healed, info);
		if (isAtMaxHealth)
		{
			SafelyDoAction(reachedMaxHealth);
		}

		return info;
	}

	/// <summary>
	/// Changes the health.
	/// </summary>
	/// <param name="healthIncrement">Health increment.</param>
	/// <param name="info">HealthChangeInfo for this change</param>
	protected void ChangeHealth(float healthIncrement, HealthChangeInfo info)
	{
		info.oldHealth = currentHealth;
		currentHealth += healthIncrement;
		currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
		info.newHealth = currentHealth;
		if (healthChanged != null)
		{
			healthChanged(info);
		}
	}

	/// <summary>
	/// A helper method for null checking actions
	/// </summary>
	/// <param name="action">Action to be done</param>
	protected void SafelyDoAction(Action action)
	{
		if (action != null)
		{
			action();
		}
	}

	/// <summary>
	/// A helper method for null checking actions
	/// </summary>
	/// <param name="action">Action to be done</param>
	/// <param name="info">The HealthChangeInfo to be passed to the Action</param>
	protected void SafelyDoAction(Action<HealthChangeInfo> action, HealthChangeInfo info)
	{
		if (action != null)
		{
			action(info);
		}
	}

	/// <summary>
	/// A helper method for null checking actions
	/// </summary>
	/// <param name="action">Action to be done</param>
	/// <param name="info">The interger to be passed to the Action</param>
	protected void SafelyDoAction(Action<float> action, float info)
	{
		if (action != null)
		{
			action(info);
		}
	}
}
