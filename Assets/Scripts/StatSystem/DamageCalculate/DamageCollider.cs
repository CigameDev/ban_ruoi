using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCollider : MonoBehaviour
{
	
	public HealthManager healthManager;

	public CharacterStatComponent charStats;
	 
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
		if (!otherOwner.alignmentProvider.CanHarm(charStats.alignmentProvider)) return;
		var damageResult = DamageCalculator.DamageCalculation(otherOwner, charStats);
		healthManager.TakeDamage(damageResult.damageAmount, collisionPosition, otherOwner.alignmentProvider, damageResult);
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
		if (charStats != null)
		{
			return;
		}

		charStats = GetComponent<CharacterStatComponent>();
	}
}
