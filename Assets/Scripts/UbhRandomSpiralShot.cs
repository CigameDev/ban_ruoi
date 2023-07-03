using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Random Spiral Shot")]
public class UbhRandomSpiralShot : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _StartAngle = 180f;

	[Range(-360f, 360f)]
	public float _ShiftAngle = 5f;

	[Range(0f, 360f)]
	public float _RandomRangeSize = 30f;

	public float _RandomSpeedMin = 1f;

	public float _RandomSpeedMax = 3f;

	public float _RandomDelayMin = 0.01f;

	public float _RandomDelayMax = 0.1f;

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
		if (_BulletNum <= 0 || _RandomSpeedMin <= 0f || _RandomSpeedMax <= 0f)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or RandomSpeedMin or RandomSpeedMax is not set.");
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
				if (0 < i && 0f <= _RandomDelayMin && 0f < _RandomDelayMax)
				{
					float waitTime = Random.Range(_RandomDelayMin, _RandomDelayMax);
					yield return StartCoroutine(UbhUtil.WaitForSeconds(waitTime));
				}
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				float bulletSpeed = Random.Range(_RandomSpeedMin, _RandomSpeedMax);
				float centerAngle = _StartAngle + _ShiftAngle * (float)i;
				float minAngle = centerAngle - _RandomRangeSize / 2f;
				float maxAngle = centerAngle + _RandomRangeSize / 2f;
				float angle = Random.Range(minAngle, maxAngle);
				ShotBullet(bullet, bulletSpeed, angle);
				AutoReleaseBulletGameObject(bullet.gameObject);
			}
			FinishedShot();
		}
	}
}
