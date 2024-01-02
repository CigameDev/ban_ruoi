using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class AbilityShooterRuntimeController : MonoBehaviour
	{
		private GameObject _owner;
		private PlaneController _planeController;
		private List<UbhShotCtrl> _shotControllers;
		public float damageMulti = 1f;
		public float rawDamage;
		public float extraDamage;
		private float _ownerDamage;
		private void Awake()
		{
			_shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
		}

		public void Init(GameObject owner)
	    {
		    _owner = owner;
		    _planeController = owner.GetComponent<PlaneController>();
		    Refresh();
	    }

		public void Refresh()
		{
			_ownerDamage = _planeController.GetCurrentDamage();
			foreach (var shot in _shotControllers)
			{
				shot.isCalculateDamage = true;
				shot.power = (_ownerDamage + rawDamage) * damageMulti + extraDamage;
			}
		}

		private void OnEnable()
		{
			// foreach (var shot in _shotControllers)
			// {
			// 	shot.OnBulletReady += OnBulletReady;
			// }
		}

		private void OnDisable()
		{
			// foreach (var shot in _shotControllers)
			// {
			// 	shot.OnBulletReady -= OnBulletReady;
			// }
		}
		private void OnBulletReady(UbhShotCtrl shotCtrl, UbhBullet ubhBullet)
		{
			// ubhBullet.onBulletHit = OnBulletHitTarget;
		}

		private bool OnBulletHitTarget(IBulletTarget targetHit, UbhBullet bullet)
		{
			return false;
		}
	}

	
}