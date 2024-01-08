using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCollider : MonoBehaviour
{
	
	public HealthManager healthManager;

	public CharacterStatComponent charStats;

	public DamageEffectManager damageEffectManager;


	protected void OnTriggerEnter2D(Collider2D c)
	{
		var damager = (IDamager)c.gameObject.GetComponent(typeof(IDamager));
		if (damager == null)
		{
			return;
		}
		LazyLoad();
		LoadStatComp();
		var otherOwner = damager.GetOwner();
		ContactPoint2D[] contacts = new ContactPoint2D[2];
		c.GetContacts(contacts);
		Vector3 collisionPosition = ConvertContactsToPosition(contacts);
		var targetAlignmetnProvider = charStats.alignmentProvider;
		if (otherOwner.alignmentProvider == targetAlignmetnProvider) return;
		if (!otherOwner.alignmentProvider.CanHarm(targetAlignmetnProvider)) return;

		
		var damageResult = DamageCalculator.DamageCalculation(otherOwner, charStats);
		if (c.tag.Equals("Blast") || c.tag.Equals("Orbit"))
		{
			var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
			damageResult = DamageCalculator.DamageCalculation(baseWeaponEffect.weaponStats, charStats);
		}

		// ApplyEffect
		if (c.gameObject.GetComponent(typeof(BaseWeaponEffect)))
		{
			var baseWeaponEffect = (BaseWeaponEffect)c.gameObject.GetComponent(typeof(BaseWeaponEffect));
			damageEffectManager.TakeEffect(baseWeaponEffect.weaponEffect, otherOwner);
		}

		healthManager.TakeDamage(damageResult.damageAmount, collisionPosition, otherOwner.alignmentProvider, damageResult);

		// DestroyBullet
        if (c.tag.Equals("PlayerBullet") || c.tag.Equals("EnemyBullet"))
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
}
