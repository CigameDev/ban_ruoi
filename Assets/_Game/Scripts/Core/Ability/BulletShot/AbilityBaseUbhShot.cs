using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public abstract class AbilityBaseUbhShot : UbhBaseShot
	{

		[Range(0f, 360f)]
		public float _Angle = 180f;
		public float _BetweenDelay = 0.1f;


		public override void Shot()
		{
			StartCoroutine(ShotCoroutine());
		}
		
		private IEnumerator ShotCoroutine()
		{
			if (_BulletNum <= 0 || _BulletSpeed <= 0f)
			{
				UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
			}
			else
			{
				if (_Shooting)
				{
					yield break;
				}
				_Shooting = true;
				for (int i = 0; i < _BulletNum; i++)
				{
					if (0 < i && 0f < _BetweenDelay)
					{
						yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
					}
					UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
					if (bullet == null)
					{
						break;
					}
					ShotBullet(bullet, _BulletSpeed, _Angle);
					AutoReleaseBulletGameObject(bullet.gameObject);
				}
			
				FinishedShot();

				if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
				{
					yield return new WaitForSeconds(bossAtkPartern.offTime);
				}
				TriggerCallback();
			}
		}

	}
	
}