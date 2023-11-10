using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Waving nWay Shot")]
public class UbhWavingNwayShot : UbhBaseShot
{
	public int _WayNum = 5;

	[Range(0f, 360f)]
	public float _WaveCenterAngle = 180f;

	[Range(0f, 360f)]
	public float _WaveRangeSize = 40f;

	[Range(0f, 10f)]
	public float _WaveSpeed = 5f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 5f;

	public float _NextLineDelay = 0.1f;

	protected override void Awake()
	{
		base.Awake();
		
	}

	private void Start()
	{
		if (bossAtkPartern != null)
		{
			_WayNum = bossAtkPartern.shotCtrlSetting.wayNum;
			_BetweenAngle = bossAtkPartern.shotCtrlSetting.betweenAngle;
			_NextLineDelay = bossAtkPartern.shotCtrlSetting.delayBetweenWave;
		}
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
				float centerAngle = _WaveCenterAngle - _WaveRangeSize / 2f * Mathf.Sin(UbhSingletonMonoBehavior<UbhTimer>.Instance.FrameCount * _WaveSpeed / 100f);
				float baseAngle = (_WayNum % 2 != 0) ? centerAngle : (centerAngle - _BetweenAngle / 2f);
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
}
