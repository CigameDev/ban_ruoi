using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class ShotBulletCtrlDelaySpecific : BaseShotTiming<ShotBulletCtrlDelaySpecific>
	{
		public List<float> delayInfo;
		public int bulletInGroup = 1;

		public override void OnStopShot()
		{
			
		}

		public override void ShotBullet(int i, UbhBullet bullet, float bulletSpeed, float angle)
		{
			bullet.StartCoroutine(DoDelayShot(GetDelayIndex(Mathf.FloorToInt(i/bulletInGroup)), i, bullet, bulletSpeed, angle));
		}

		private float GetDelayIndex(int i)
		{
			if (delayInfo != null && delayInfo.Count > i)
			{
				if (delayInfo.Count > i)
				{
					return delayInfo[i];
				}

				if (delayInfo.Count > 0)
				{
					return delayInfo[^1];
				}
			}

			return 0;
		}

		private IEnumerator DoDelayShot(float f, int i, UbhBullet bullet, float bulletSpeed, float angle)
		{
			yield return new WaitForSeconds(f);
			base.ShotBullet(i, bullet, bulletSpeed, angle);
		}

		public override IShotBulletCtrl Clone()
		{
			var clone = (ShotBulletCtrlDelaySpecific)base.Clone();
			clone.delayInfo = delayInfo;
			clone.bulletInGroup = bulletInGroup;
			return base.Clone();
		}
	}
	
}