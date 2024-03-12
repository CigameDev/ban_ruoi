using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class DealDamageAgentBulletRuntime : DealDamageAgent
	{
        
		private void OnEnable()
		{
			bullet = null;
		}
		public void SetBullet(UbhBullet ubhBullet)
		{
			bullet = ubhBullet;
		}
	}
	
}