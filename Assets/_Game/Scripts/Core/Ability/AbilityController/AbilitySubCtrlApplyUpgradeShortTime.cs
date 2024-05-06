using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class AbilitySubCtrlApplyUpgradeShortTime : BaseAbilitySubController<AbilitySubCtrlApplyUpgradeShortTime>
	{
		[SerializeReference]
		public IAbilityUpgradeController upgradeApply;

		public float timeApply;
		public float delayApply;
		public float cooldownApply;
		private IAbilityUpgradeController _runtimeUpgrade;
		private Coroutine _crApplyUpgrade;
		public BoolVariable toggleSpdUp;

		public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
		{
			base.Init(abilityShooterRuntimeController);
			_runtimeUpgrade = upgradeApply.Clone();
			_runtimeUpgrade.Init(abilityShooterRuntimeController);
		}

		protected override void OnActive()
		{
			_crApplyUpgrade = _abilityShooterRuntime.StartCoroutine(IEApplyUpgrade());
		}

		protected override void OnDeActive()
		{
			ApplyDowngrade();
			if (_crApplyUpgrade != null)
			{
				_abilityShooterRuntime.StopCoroutine(_crApplyUpgrade);
				_crApplyUpgrade = null;
			}
		}

		
		private IEnumerator IEApplyUpgrade()
		{
			yield return new WaitForSeconds(delayApply);
			while (true)
			{
				ApplyUpgrade();
				toggleSpdUp.Value = true;
				yield return new WaitForSeconds(timeApply);
				ApplyDowngrade();
				toggleSpdUp.Value = false;
				yield return new WaitForSeconds(cooldownApply);
			}
		}

		private void ApplyUpgrade()
		{
			_runtimeUpgrade.Upgrade();
		}
		private void ApplyDowngrade()
		{
			_runtimeUpgrade.DownGrade();
		}

		public override IAbilitySubController Clone()
		{
			var clone = (AbilitySubCtrlApplyUpgradeShortTime)base.Clone();
			clone.upgradeApply = upgradeApply;
			clone.delayApply = delayApply;
			clone.timeApply = timeApply;
			clone.cooldownApply = cooldownApply;
			clone.toggleSpdUp = toggleSpdUp;
			return clone;
		}
	}
	
}