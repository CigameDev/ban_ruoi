using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class ShotBulletAtLockOn : BaseShotBulletCtrl
	{
		public override void OnGetBulletDone(UbhBullet bullet, int i)
		{
			base.OnGetBulletDone(bullet, i);
			if (shotCtrl.TargetLockOnInfo != null)
			{
				bullet.transform.position = shotCtrl.TargetLockOnInfo.GetPosition();
			}
		}

		public override void OnStopShot()
		{
			
		}

		public override IShotBulletCtrl Clone()
		{
			return new ShotBulletAtLockOn();
		}
	}
	
}