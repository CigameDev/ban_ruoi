using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Hole Circle Shot")]
public class UbhHoleCircleShot : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _HoleCenterAngle = 180f;

	[Range(0f, 360f)]
	public float _HoleSize = 20f;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Shot()
	{
		if (_BulletNum <= 0 || _BulletSpeed <= 0f)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
			return;
		}
		_HoleCenterAngle = UbhUtil.Get360Angle(_HoleCenterAngle);
		float num = _HoleCenterAngle - _HoleSize / 2f;
		float num2 = _HoleCenterAngle + _HoleSize / 2f;
		float num3 = 360f / (float)_BulletNum;
		for (int i = 0; i < _BulletNum; i++)
		{
			float num4 = num3 * (float)i;
			if (!(num <= num4) || !(num4 <= num2))
			{
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				ShotBullet(bullet, _BulletSpeed, num4);
				AutoReleaseBulletGameObject(bullet.gameObject);
			}
		}
		FinishedShot();
	}
}
