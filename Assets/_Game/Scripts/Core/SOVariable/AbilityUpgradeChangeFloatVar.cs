using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class AbilityUpgradeChangeFloatVar: AbilityUpgradeController<AbilityUpgradeChangeFloatVar>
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
	}
	
}