using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Circle Shot")]
public class UbhCircleShot : UbhBaseShot
{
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
		float num = 360f / (float)_BulletNum;
		for (int i = 0; i < _BulletNum; i++)
		{
			UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
			if (bullet == null)
			{
				break;
			}
			float angle = num * (float)i;
			ShotBullet(bullet, _BulletSpeed, angle);
			AutoReleaseBulletGameObject(bullet.gameObject);
		}
		FinishedShot();
	}
}
