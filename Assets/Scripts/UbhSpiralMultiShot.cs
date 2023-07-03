using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Spiral Multi Shot")]
public class UbhSpiralMultiShot : UbhBaseShot
{
	public int _SpiralWayNum = 4;

	[Range(0f, 360f)]
	public float _StartAngle = 180f;

	[Range(-360f, 360f)]
	public float _ShiftAngle = 5f;

	public float _BetweenDelay = 0.2f;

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
		if (_BulletNum <= 0 || _BulletSpeed <= 0f || _SpiralWayNum <= 0)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed or SpiralWayNum is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			float spiralWayShiftAngle = 360f / (float)_SpiralWayNum;
			int spiralWayIndex = 0;
			for (int i = 0; i < _BulletNum; i++)
			{
				if (_SpiralWayNum <= spiralWayIndex)
				{
					spiralWayIndex = 0;
					if (0f < _BetweenDelay)
					{
						yield return StartCoroutine(UbhUtil.WaitForSeconds(_BetweenDelay));
					}
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				ShotBullet(angle: _StartAngle + spiralWayShiftAngle * (float)spiralWayIndex + _ShiftAngle * Mathf.Floor(i / _SpiralWayNum), bullet: bullet, speed: _BulletSpeed);
				AutoReleaseBulletGameObject(bullet.gameObject);
				spiralWayIndex++;
			}
			FinishedShot();
		}
	}
}
