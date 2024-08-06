using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class BaseAbilityAttackPatternController : AbilityShooterRuntimeController
	{
		public AbilityAttackPatternController atkParternController;
		
		

		public override void RefreshShotControllerList()
		{
			atkParternController.Refresh();
			base.RefreshShotControllerList();
		}
	}
	
}