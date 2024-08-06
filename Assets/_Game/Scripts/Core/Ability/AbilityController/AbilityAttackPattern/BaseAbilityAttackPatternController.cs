using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class BaseAbilityAttackPatternController : AbilityShooterRuntimeController
	{
		public AbilityAttackPatternController atkParternController;

		protected override IEnumerator IERefresh()
		{
			atkParternController.Refresh();
			_shotControllers = GetComponentsInChildren<UbhShotCtrl>().ToList();
			return base.IERefresh();
		}

	}
	
}