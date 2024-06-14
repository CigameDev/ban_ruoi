using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class AbilityUpgradeChangeFloatVar: AbilityUpgradeController<AbilityUpgradeChangeFloatVar>,IDatabaseUpdate
	{
		public FloatVariable floatVariable;
		public float value;
		private float _originValue;
		protected override void DoUpgrade()
		{
			_originValue = floatVariable.Value;
			floatVariable.Value = value;
		}

		protected override void DoDownGrade()
		{
			floatVariable.Value = _originValue;
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone =  (AbilityUpgradeChangeFloatVar)base.Clone();
			clone.floatVariable = floatVariable;
			clone.value = value;
			return clone;
		}

		public object BuildUpgradeController(string[] configs)
		{
			throw new System.NotImplementedException();
		}

		public bool IsCanReload()
		{
			return false;
		}

		public void DoUpdate(string[] infoConfigs)
		{
			value = Convert.ToSingle(infoConfigs[1]);
			priority = LogicUtils.GetPriorityInConfig(infoConfigs);
		}

		public void SetCanReload(bool canReload)
		{
			
		}
	}
	
}