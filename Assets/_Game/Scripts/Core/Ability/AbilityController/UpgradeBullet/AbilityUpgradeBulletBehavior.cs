using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	/// <summary>
	/// add custom behavior on bullet
	/// </summary>
	[System.Serializable]
	public class AbilityUpgradeBulletBehavior : AbilityUpgradeController<AbilityUpgradeBulletBehavior>
	{
		[SerializeReference] public IBulletBehavior bulletBehavior;

		private List<UbhBaseShot> _baseShots = new();
		private IBulletBehavior _cacheBulletBehavior;

		protected override void DoUpgrade()
		{
			foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
			{
				foreach (var shot in shotCtrl._ShotList)
				{
					_baseShots.Add(shot._ShotObj);
					_baseShots[^1].OnBulletReady += OnBulletReady;
				}
			}
		}

		private void OnBulletReady(UbhBullet bullet)
		{
			_cacheBulletBehavior = bulletBehavior.Clone();
			bullet.AddBulletBehavior(_cacheBulletBehavior);
		}


		protected override void DoDownGrade()
		{
			foreach (var shot in _baseShots)
			{
				shot.OnBulletReady -= OnBulletReady;
			}
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeBulletBehavior)base.Clone();
			clone.bulletBehavior = this.bulletBehavior.Clone();
			return clone;
		}
	}
	
}