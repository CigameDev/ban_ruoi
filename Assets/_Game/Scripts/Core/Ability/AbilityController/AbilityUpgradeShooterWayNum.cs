using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeShooterWayNum : AbilityUpgradeController<AbilityUpgradeShooterWayNum>
	{
		public ValueModified valueModified;
		private List<ISpreadConfig> _baseShots = new();
		private List<int> _originValue;

		protected override void DoUpgrade()
		{
			_baseShots = new List<ISpreadConfig>();
			_originValue = new List<int>();
			foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
			{
				foreach (var shot in shotCtrl._ShotList)
				{
					if (shot._ShotObj is ISpreadConfig spreadConfig)
					{
						_originValue.Add(spreadConfig.GetCurrentWayNum());
						_baseShots.Add(spreadConfig);
						spreadConfig.UpdateWayNum((int)valueModified.GetValue(spreadConfig.GetCurrentWayNum()), true);
					}
				}
			}
		}

		protected override void DoDownGrade()
		{
			for (int i = 0; i < _baseShots.Count; i++)
			{
				_baseShots[i].UpdateWayNum(_originValue[i], true);
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeShooterWayNum)base.Clone();
			clone.valueModified = this.valueModified.Clone();
			return clone;
		}
	}
	
}