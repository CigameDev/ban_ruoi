using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotInstant : UbhBaseShot
{

	public float _NextLineDelay = 0.5f;
	
	public override void Shot()
    {
		StartCoroutine(StartShotRoutine());
	}

	private IEnumerator StartShotRoutine()
    {
		int wayIndex = 0;
		for (int i = 0; i < _BulletNum; i++)
		{
			if (i < _BulletNum)
			{
				wayIndex = 0;
				if (0f < _NextLineDelay)
				{
					yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
				}
			}
			if (findTargetShot.GetTargetTransform(out var targetShot, transform))
			{
				UbhBullet bullet = GetBullet(transform.position, transform.rotation);
				if (bullet == null)
				{
					yield break;
				}

				//_lastTime = Time.time;

				ShotBullet(bullet, _BulletSpeed, 35f);
				if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
				{
					receiveTarget.SetTargetTransform(targetShot.GetComponent<ISupplyPosition>());
				}

				OnAttackAfterAim -= bullet.TryEnterAttack;
				OnAttackAfterAim += bullet.TryEnterAttack;
				// bullet.SetDestroyDelay(timeDone);
			}
			wayIndex++;
		}
	}
}
