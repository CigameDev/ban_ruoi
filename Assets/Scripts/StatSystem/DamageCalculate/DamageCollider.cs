using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DamageCollider : MonoBehaviour,IBulletTarget
{
	
	public HealthManager healthManager;

	public CharacterStatComponent charStats;

	public DamageEffectManager damageEffectManager;

	private void OnEnable()
	{
		
	}

	private void OnDisable()
	{
		RaiseEndLifeEvent();
	}

	private IBulletDealDamage _bullet;
	protected void OnTriggerEnter2D(Collider2D c)
	{
		var damager = (IDamager)c.gameObject.GetComponent<IDamager>();
		if (damager == null)
		{
			return;
		}

		_bullet = null;
		// DestroyBullet
		if (c.tag.Equals("PlayerBullet") || c.tag.Equals("EnemyBullet"))
		{
			if (c.TryGetComponent<IBulletDealDamage>(out _bullet))
			{
				_bullet?.HitTargetBefore(this);
			}
		}
		
		LazyLoad();
		LoadStatComp();
		var otherOwner = damager.GetOwner();
		Vector3 collisionPosition = c.transform.position;
		var targetAlignmetnProvider = charStats.alignmentProvider;
		if (otherOwner.alignmentProvider == targetAlignmetnProvider) return;
		if (!otherOwner.alignmentProvider.CanHarm(targetAlignmetnProvider)) return;

		
		var damageResult = DamageCalculator.DamageCalculation(otherOwner, charStats);
		// Debug.Log($"damage deal is {damageResult.damageAmount}");
		if (c.tag.Equals("Blast") || c.tag.Equals("Orbit"))
		{
			var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
			damageResult = DamageCalculator.DamageCalculation(baseWeaponEffect.weaponStats, charStats);
		}

		// ApplyEffect
		if (c.gameObject.GetComponent(typeof(BaseWeaponEffect)))
		{
			var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
			if(damageEffectManager.enabled) damageEffectManager.TakeEffect(baseWeaponEffect.weaponEffect, otherOwner, collisionPosition);
		}

		if (_bullet != null && _bullet.IsDmgOnImpact())
		{
			healthManager.TakeDamage(damageResult.damageAmount, collisionPosition, otherOwner.alignmentProvider, damageResult);
		}

		if (_bullet != null)
		{
			_bullet?.HitTarget(this);
		}
		else
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(c.gameObject);
		}
		
		
	}

	/// <summary>
	/// Averages the contacts to get the position.
	/// </summary>
	/// <returns>The average position.</returns>
	/// <param name="contacts">Contacts.</param>
	protected Vector2 ConvertContactsToPosition(ContactPoint2D[] contacts)
	{
		Vector2 output = Vector2.zero;
		int length = contacts.Length;

		if (length == 0)
		{
			return output;
		}

		for (int i = 0; i < length; i++)
		{
			output += contacts[i].point;
		}

		output = output / length;
		return output;
	}
	protected void LazyLoad()
	{
		if (healthManager != null)
		{
			return;
		}

		healthManager = GetComponent<HealthManager>();
	}

	protected void LoadStatComp() {
		if (charStats != null && charStats.alignment != null)
		{
			return;
		}

		charStats = GetComponent<CharacterStatComponent>();
	}

	protected void LoadDamageEffect()
    {
		if (damageEffectManager != null) return;
		damageEffectManager = GetComponent<DamageEffectManager>();
	}

	public void OnHit(float power)
	{
		
	}

	private UnityAction<GameObject> _onEndLife;
	
	private void RaiseEndLifeEvent()
	{
		_onEndLife?.Invoke(gameObject);
		_onEndLife = null;
	}
	public void RegisterOnEndLife(UnityAction<GameObject> action)
	{
		_onEndLife += action;
	}

	public void UnRegisterOnEndLife(UnityAction<GameObject> action)
	{
		_onEndLife -= action;
	}
}
