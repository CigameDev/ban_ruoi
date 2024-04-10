using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/nWay Shot")]
public class UbhNwayShot : UbhBaseShot
{
	public int _WayNum = 5;

	public bool OddIgnore;

	[Range(0f, 360f)]
	public float _CenterAngle = 180f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 10f;

	public float _NextLineDelay = 0.1f;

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
		if (_BulletNum <= 0 || _BulletSpeed <= 0f || _WayNum <= 0)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or WayNum is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			int wayIndex = 0;
			for (int i = 0; i < _BulletNum; i++)
			{
				if (_WayNum <= wayIndex)
				{
					wayIndex = 0;
					if (0f < _NextLineDelay)
					{
						yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
					}
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
				if (OddIgnore) baseAngle = _CenterAngle;
				ShotBullet(angle: UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle), bullet: bullet, speed: _BulletSpeed);
				AutoReleaseBulletGameObject(bullet.gameObject);
				wayIndex++;
			}
			FinishedShot();
			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
	}

	public override void UpdateBulletNum(int newBulletNum)
	{
		base.UpdateBulletNum(newBulletNum);
		_WayNum = newBulletNum;
	}
}
