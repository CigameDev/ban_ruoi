using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Spiral Shot")]
public class UbhSpiralShot : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _StartAngle = 180f;

	[Range(-360f, 360f)]
	public float _ShiftAngle = 5f;

	public float _BetweenDelay = 0.2f;

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		if (bossAtkPartern != null && bossAtkPartern.prefab != null)
		{
			_ShiftAngle = bossAtkPartern.shotCtrlSetting.shiftAngle;
			_BetweenDelay = bossAtkPartern.shotCtrlSetting.delayBetweenWave;
		}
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
				ShotBullet(angle: _StartAngle + _ShiftAngle * (float)i, bullet: bullet, speed: _BulletSpeed);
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
