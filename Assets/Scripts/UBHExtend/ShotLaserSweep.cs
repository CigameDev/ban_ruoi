using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaserSweep : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _Angle = 180f;

	public float _BetweenDelay = 0.1f;

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool _Aiming;

	public float stopLaser = 0.5f;

	private EnemyController enemy;

	private MeshRenderer enemyRenderer;

	public Transform startPoint;

	public Transform endPoint;

	public BossController boss;

	public float sweapSpeed = 0.25f;

	public float aimTime = 0.7f;

	public float startAngle = -45;

	public float endAngle = 15;

	protected override void Awake()
	{
		base.Awake();
		
	}

    private void Start()
    {
		if (bossAtkPartern != null)
		{
			aimTime = bossAtkPartern.shotCtrlSetting.aimTime;
			sweapSpeed = bossAtkPartern.shotCtrlSetting.laserSweapSpeed > 0? bossAtkPartern.shotCtrlSetting.laserSweapSpeed:0.25f;
			startAngle = bossAtkPartern.shotCtrlSetting.laserSweapStartAngle;
			endAngle = bossAtkPartern.shotCtrlSetting.laserSweapEndAngle;
		}

		enemy = FindInParents<EnemyController>(gameObject);
		enemyRenderer = enemy.GetComponentInChildren<MeshRenderer>();
	}

    public override void Shot()
	{
		if (_Shooting)
		{
			return;
		}
		Debug.Log($"countShot {countShot}");
		if (_repeat > 1 && countShot >= _repeat)
		{
			countShot = 0;
		}
		
		
		if (_Aiming)
		{
			StartCoroutine(AimingCoroutine());
		}
	}

	private void AimTarget()
	{
		_Angle = startAngle;
		if (countShot % 2 == 1) _Angle = startAngle * -1;
		if (enemyRenderer != null) enemyRenderer.transform.SetEulerAnglesZ(_Angle);
		aimingLine.SetActive(true);
		ShotCtrl.transform.SetEulerAnglesZ(_Angle + 180);
	}

	private IEnumerator AimingCoroutine()
	{
		float selfFrameCnt = 0;
		while (_Aiming && selfFrameCnt <= aimTime)
		{
			AimTarget();
			selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
		}
		yield return new WaitForSeconds(0.3f);
		aimingLine.SetActive(false);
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

				bullet.transform.SetParent(transform);
				var laser = bullet.GetComponent<LaserBeam>();
				var dmg = bossAtkPartern.shotCtrlSetting.dmgMultiply * damage;
				laser.UpdatePower(dmg);
				
				laser.gameObject.SetActive(true);
				laser.actvieLaser();
				//ShotBullet(bullet, _BulletSpeed, _Angle);
				var angle = _Angle;
				var end = endAngle;
				if (countShot % 2 == 1) {
					end = endAngle*-1;
				}
				float selfTimeCount = 0f;
				var enemyTransform = enemyRenderer.transform;
				enemyTransform.SetEulerAnglesZ(angle);
				var endValue = Mathf.Abs(end - angle);
				if (countShot % 2 == 1)
				{
					while (Mathf.Abs(enemyTransform.eulerAngles.z - angle) <= endValue)
					{
						angle -= selfTimeCount;
						ShotCtrl.transform.SetEulerAnglesZ(angle + 180);
						enemyTransform.SetEulerAnglesZ(angle);
						selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * sweapSpeed;
						yield return 0;
					}
				} else
                {
					while (Mathf.Abs(enemyTransform.eulerAngles.z - angle) >= endValue)
					{
						angle += selfTimeCount;
						ShotCtrl.transform.SetEulerAnglesZ(angle + 180);
						enemyTransform.SetEulerAnglesZ(angle);
						selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * sweapSpeed;
						yield return 0;
					}
				}
				laser.Reset();
				laser.gameObject.SetActive(value: false);
				if (enemyRenderer != null) enemyRenderer.transform.SetEulerAnglesZ(0);
			}
			FinishedShot();
			countShot++;
		}
	}

	private T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null) return null;
		var comp = go.GetComponent<T>();

		if (comp != null) return comp;

		var t = go.transform.parent;
		while (t != null && comp == null)
		{
			comp = t.gameObject.GetComponent<T>();
			t = t.parent;
		}

		return comp;
	}

}
