using System.Collections;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Homing Shot")]
public class UbhHomingShot : UbhBaseShot
{
	public float _BetweenDelay = 0.1f;

	public float _HomingAngleSpeed = 20f;

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool twoWays;

	protected override void Awake()
	{
		base.Awake();
	}

    private void Start()
    {
        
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
				if (_TargetTransform == null && _SetTargetFromTag)
				{
					_TargetTransform = UbhUtil.GetTransformFromTagName(_TargetTagName);
				}
				bullet.transform.rotation = new Quaternion(0, 0, 0, 0);
				var missile = bullet.GetComponent<MissileProjectile>();
				if (i % 2 == 0)
                {
					missile.oppositePos = -1;
				} else
                {
					missile.oppositePos = 1;
                }
				ShotBullet(angle: UbhUtil.GetAngleFromTwoPosition(base.transform, _TargetTransform, base.ShotCtrl._AxisMove), bullet: bullet, speed: _BulletSpeed, homing: true, homingTarget: _TargetTransform, homingAngleSpeed: _HomingAngleSpeed);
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
