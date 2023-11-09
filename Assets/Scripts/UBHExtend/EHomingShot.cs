using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EHomingShot : UbhBaseShot
{
	public float _BetweenDelay = 0.1f;

	public float _HomingAngleSpeed = 100f;

	public bool isRight;

	private Vector3 curvePointOffset;

	protected override void Awake()
	{
		base.Awake();
	}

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
                
                if (bullet.TryGetComponent(out EHomingBullet homingBullet))
                {
					homingBullet.SetDirectionRight(isRight);
					if (curvePointOffset != null)
					{
						homingBullet.UpdateCurvePoint(curvePointOffset);
					}
				}
				ShotBullet(angle: UbhUtil.GetAngleFromTwoPosition(base.transform, bullet.transform, base.ShotCtrl._AxisMove), bullet: bullet, speed: _BulletSpeed, homing: true, homingTarget: bullet.transform, homingAngleSpeed: _HomingAngleSpeed);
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

	public void SetCurveOffset(Vector3 offset)
    {
		curvePointOffset = offset;

	}
}
