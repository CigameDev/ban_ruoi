using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotLaserSweep : UbhLinearShot
{

	public bool _SetTargetFromTag = true;

	public string _TargetTagName = "Player";

	public Transform _TargetTransform;

	public bool _Aiming;

	public GameObject aimingLine;

	public float stopLaser = 0.5f;

	private EnemyController enemy;

	private MeshRenderer enemyRenderer;

	public Transform startPoint;

	public Transform endPoint;

	public BossController boss;

	public float sweapSpeed = 0.25f;

	public float aimTime = 0.7f;

	protected override void Awake()
	{
		base.Awake();
		
	}

    private void Start()
    {
		if (bossAtkPartern != null)
		{
			aimTime = bossAtkPartern.shotCtrlSetting.aimTime;
			sweapSpeed = bossAtkPartern.shotCtrlSetting.laserSweepSpeed;
		}
	}

    public override void Shot()
	{
		if (_Shooting)
		{
			return;
		}
		enemy = FindInParents<EnemyController>(gameObject);
		enemyRenderer = enemy.GetComponentInChildren<MeshRenderer>();
		
        if (countShot == 0)
        {
			if(boss == null)boss = enemy.GetComponent<BossController>();
			boss.BossMoveToCenter();
			boss.canMove = false;
			boss.transform.SetEulerAnglesZ(0);
			aimingLine.SetActive(false);
			AimTarget();
		}
		if (_repeat > 1 && countShot == _repeat)
		{
			base.ShotCtrl.StopShotRoutine();
			aimingLine.SetActive(false);

			_Shooting = false;
			boss.canMove = true;
			base.TriggerCallback();
			return;
		}
			//base.Shot(); 

			if (_Aiming)
		{
			StartCoroutine(AimingCoroutine());
		}
	}

	private void AimTarget()
	{
		var target = startPoint;
		if (countShot % 2 == 1) target = endPoint;
		_Angle = UbhUtil.GetAngleFromTwoPosition(base.transform, target, base.ShotCtrl._AxisMove);

		//enemy.transform.SetEulerAnglesZ(_Angle);
		if (enemyRenderer != null) enemyRenderer.transform.SetEulerAnglesZ(_Angle + 180);
		aimingLine.SetActive(true);
		transform.SetEulerAnglesZ(_Angle);
	}

	private IEnumerator AimingCoroutine()
	{
		yield return new WaitUntil(()=>enemy.checkCurState == EnemyStates.Idle);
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

				bullet.transform.SetParent(enemyRenderer.transform);
				var laser = bullet.GetComponent<LaserBeam>();
				var dmg = bossAtkPartern.shotCtrlSetting.dmgMultiply * damage;
				laser.UpdatePower(dmg);
				//laser.transform.SetEulerAnglesZ(180);
				laser.gameObject.SetActive(true);
				laser.actvieLaser();
				//ShotBullet(bullet, _BulletSpeed, _Angle);
				var start = startPoint;
				var end = endPoint;
				if (countShot % 2 == 1) {
					start = endPoint;
					end = startPoint;
				}
				float selfTimeCount = 0f;

				while (Mathf.Abs(transform.eulerAngles.z - Mathf.Abs(_Angle)) > 30)
                {
					var target = Vector3.Lerp(start.position, end.position, selfTimeCount);
					
					var angle = GetZangleFromTwoPosition(base.transform.position, target);
					transform.SetEulerAnglesZ(angle);
					if (enemyRenderer != null) enemyRenderer.transform.SetEulerAnglesZ(angle + 180);
					selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * sweapSpeed;
					yield return 0;
				}
				yield return new WaitUntil(() => Mathf.Abs(transform.eulerAngles.z - Mathf.Abs(_Angle)) < 30);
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

	private float GetZangleFromTwoPosition(Vector3 fromTrans, Vector3 toTrans)
	{
		if (fromTrans == null || toTrans == null)
		{
			return 0f;
		}
		Vector3 position = toTrans;
		float x = position.x;
		Vector3 position2 = fromTrans;
		float y = x - position2.x;
		Vector3 position3 = toTrans;
		float y2 = position3.y;
		Vector3 position4 = fromTrans;
		float x2 = y2 - position4.y;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - UbhUtil.Get360Angle(angle);
	}
}
