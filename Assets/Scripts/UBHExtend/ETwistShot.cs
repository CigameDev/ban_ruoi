using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ETwistShot : UbhBaseShot
{
	public int _WayNum = 4;

	[Range(0f, 360f)]
	public float _CenterAngle = 180f;

	[Range(0f, 360f)]
	public float _WaveRangeSize = 40f;

	[Range(0f, 30f)]
	public float _WaveSpeed = 10f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 10f;

	public float _NextLineDelay = 0.1f;

    private GameObject prefab;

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
                if (0 < i && 0f < _NextLineDelay)
                {
                    yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
                }
                if (_WayNum <= wayIndex)
				{
					wayIndex = 0;
					 
				}

				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation, false, prefab);
				if (bullet == null)
				{
					break;
				}
				float baseAngle = (_WayNum % 2 != 0) ? _CenterAngle : (_CenterAngle - _BetweenAngle / 2f);
				ShotBullet(angle: UbhUtil.GetShiftedAngle(wayIndex, baseAngle, _BetweenAngle), bullet: bullet, speed: _BulletSpeed, homing: false, homingTarget: null,
					homingAngleSpeed: 0f, wave: true, waveSpeed: _WaveSpeed, waveRangeSize: _WaveRangeSize);
				AutoReleaseBulletGameObject(bullet.gameObject);
				wayIndex++;
			}
			FinishedShot();
		}
	}

	public override void SetBulletPrefab(GameObject obj)
    {
		prefab = obj;
    }
}
