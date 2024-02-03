using System.Collections;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeShooterFindTarget : AbilityUpgradeController<AbilityUpgradeShooterFindTarget>
	{
		[FormerlySerializedAs("selectPosition")] [SerializeReference] public IFindTarget findTarget;
		private List<ICustomFindTarget> _baseShots = new();
		private List<IFindTarget> _originSelectPositions;

		protected override void DoUpgrade()
		{
			_baseShots = new List<ICustomFindTarget>();
			_originSelectPositions = new List<IFindTarget>();
			foreach (var shotCtrl in _abilityRuntimeCtrl._shotControllers)
			{
				foreach (var shot in shotCtrl._ShotList)
				{
					if (shot._ShotObj is ICustomFindTarget iFindTarget)
					{
						_originSelectPositions.Add(iFindTarget.GetCurrentSelectTargetPattern());
						_baseShots.Add(iFindTarget);
						iFindTarget.UpdateSelectTargetPattern(
							(IFindTarget)SerializationUtility.CreateCopy(findTarget));
					}
				}
			}
		}

		protected override void DoDownGrade()
		{
			for (int i = 0; i < _baseShots.Count; i++)
			{
				_baseShots[i].UpdateSelectTargetPattern(_originSelectPositions[i]);
			}
		}


		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeShooterFindTarget)base.Clone();
			clone.findTarget = (IFindTarget)SerializationUtility.CreateCopy(findTarget);
			return clone;
		}
	}
	
}