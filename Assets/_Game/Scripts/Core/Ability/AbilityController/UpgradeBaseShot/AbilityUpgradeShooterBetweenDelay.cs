using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeShooterBetweenDelay : AbilityUpgradeController<AbilityUpgradeShooterBetweenDelay>
	{
		public ValueModified valueModified;
		private List<ILinearConfig> _baseShots = new();
		private List<float> _originValue;

		protected override void DoUpgrade()
		{
			_baseShots = new List<ILinearConfig>();
			_originValue = new List<float>();
			foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
			{
				foreach (var shot in shotCtrl._ShotList)
				{
					if (shot._ShotObj is ILinearConfig shotLinear)
					{
						_originValue.Add(shotLinear.GetBetweenDelay());
						_baseShots.Add(shotLinear);
						shotLinear.UpdateBetweenDelay(valueModified.GetValue(shotLinear.GetBetweenDelay()));
					}
				}
			}
		}

		protected override void DoDownGrade()
		{
			for (int i = 0; i < _baseShots.Count; i++)
			{
				_baseShots[i].UpdateBetweenDelay(_originValue[i]);
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeShooterBetweenDelay)base.Clone();
			clone.valueModified = this.valueModified.Clone();
			return clone;
		}
	}
	
}