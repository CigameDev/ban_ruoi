using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class AbilityUpgradeAddShotCtrl : AbilityUpgradeController<AbilityUpgradeAddShotCtrl>
	{
		public GameObject prefabShooter;
		private UbhShotCtrl _ubhShotCtrl;
		private GameObject _newShooter;

		public override void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
		{
			base.Init(abilityShooterRuntimeController);
			bool originPrefabState = prefabShooter.activeSelf;
			if (originPrefabState)
			{
				//turn off prefab to instance not trigger on enable 
				prefabShooter.SetActive(false);
			}
			_newShooter = Object.Instantiate(prefabShooter, _abilityRuntimeCtrl.transform);
			_ubhShotCtrl = _newShooter.GetComponent<UbhShotCtrl>();
			// foreach (var s in )
			// {
				if (_ubhShotCtrl._StartOnAwake)
				{
					_ubhShotCtrl._StartOnAwake = false;
					Debug.LogWarning("Ability Add ShotCtrl should not start on awake");
				}
			// }

			if (originPrefabState)
			{
				prefabShooter.SetActive(true);
			}
			_newShooter.gameObject.SetActive(false);
		}

		protected override void DoUpgrade()
		{
			_newShooter.gameObject.SetActive(true);
			// foreach (var s in _ubhShotCtrls)
			// {
			//     _abilityRuntimeCtrl.RegisterShotCtrl(s);
			// }
			// _abilityRuntimeCtrl.RefreshShotControllerList();
			_abilityRuntimeCtrl.RegisterShotCtrl(_ubhShotCtrl);
		}

		protected override void DoDownGrade()
		{
			_ubhShotCtrl.StopShotRoutine();
			_ubhShotCtrl.gameObject.SetActive(false);
			_abilityRuntimeCtrl.UnRegisterShotCtrl(_ubhShotCtrl);
			// for (int i = _ubhShotCtrls.Count - 1; i >= 0; i--)
			// {
			// 	_ubhShotCtrls[i].gameObject.SetActive(false);
			// 	_abilityRuntimeCtrl.UnRegisterShotCtrl(_ubhShotCtrls[i]);
			// }
		}

		public override IAbilityUpgradeController Clone()
		{
			var clone = (AbilityUpgradeAddShotCtrl)base.Clone();
			clone.prefabShooter = this.prefabShooter;
			return clone;
		}
	}
	
}