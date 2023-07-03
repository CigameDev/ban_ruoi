using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Spiral Multi nWay Shot")]
public class UbhSpiralMultiNwayShot : UbhBaseShot
{
	public int _SpiralWayNum = 4;

	public int _WayNum = 5;

	[Range(0f, 360f)]
	public float _StartAngle = 180f;

	[Range(-360f, 360f)]
	public float _ShiftAngle = 5f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 5f;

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
		if (_BulletNum <= 0 || _BulletSpeed <= 0f || _WayNum <= 0 || _SpiralWayNum <= 0)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or WayNum or SpiralWayNum is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			float spiralWayShiftAngle = 360f / (float)_SpiralWayNum;
			int wayIndex = 0;
			int spiralWayIndex = 0;
			for (int i = 0; i < _BulletNum; i++)
			{
				if (_WayNum <= wayIndex)
				{
					wayIndex = 0;
					spiralWayIndex++;
					if (_SpiralWayNum <= spiralWayIndex)
					{
						spiralWayIndex = 0;
						if (0f < _NextLineDelay)
						{
							yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
						}
					}
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				float centerAngle = _StartAngle + spiralWayShiftAngle * (float)spiralWayIndex + _ShiftAngle * Mathf.Floor(i / _WayNum);
				float baseAngle = (_WayNum % 2 != 0) ? centerAngle : (centerAngle - _BetweenAngle / 2f);
				ShotBullet(angle: UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle), bullet: bullet, speed: _BulletSpeed);
				AutoReleaseBulletGameObject(bullet.gameObject);
				wayIndex++;
			}
			FinishedShot();
		}
	}
}
