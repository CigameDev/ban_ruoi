using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class ShotCtrlCondition : UbhShotCtrl
	{
		[SerializeReference]
		public ICondition conditionShot;

		protected override void OnEnable()
		{
			base.OnEnable();
			conditionShot.RegisterListenConditionChanged(OnConditionChanged);
		}


		protected override void OnDisable()
		{
			conditionShot.UnRegisterConditionChanged(OnConditionChanged);
			base.OnDisable();
		}
		
		
		private void OnConditionChanged()
		{
			if (conditionShot.IsMeetCondition())
			{
				DoShot();
			}
		}
	}
	
}