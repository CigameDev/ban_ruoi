using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileProjectile : UbhBullet, IDamager
{
	public float oppositePos = 1;
	public bool isEnemyMissle = false;
	public float speedPhase1;
	public float speedAfterLock;
	public float findTargetDelay;
	[SerializeField] private ParticleSystem particle;
	private Vector3 curvePointOffset;
	private System.Random enemyRandom = new System.Random();
	private float findTargetCountdown;
	
	// Start is called before the first frame update
	void Start()
    {
		ApplySettings();
	}

	public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
	{
		var settings = GameServiceManager.Instance.weaponSettings;
		if (axisMove == UbhUtil.AXIS.X_AND_Z)
		{
			base.transform.SetEulerAnglesY(0f - angle);
		}
		else
		{
			base.transform.SetEulerAnglesZ(angle);
		}
		float selfTimeCount = 0f;
		float selfFrameCnt = 0f;
		Vector3 target = new Vector3(0, 100f, 0);
		if (isEnemyMissle)
        {
			target = FindPlayerTarget();
			curvePointOffset.y = Mathf.Abs(curvePointOffset.y); 
		} else
        {
			target = FindTarget();
		}
		if (target.x < 0)
		{
			curvePointOffset = new Vector3(curvePointOffset.x * oppositePos, curvePointOffset.y, 0);
		} else if(target.x >= 0 && oppositePos != -1)
        {
			curvePointOffset = new Vector3(curvePointOffset.x * oppositePos * -1, curvePointOffset.y, 0);
		}
        var curvePoint = base.transform.position + curvePointOffset;
		var curPos = base.transform.position;
		while (true)
		{
			if (selfFrameCnt < 0.5f) {
				var curveSpeed = settings.missleSpeed;
				if (isEnemyMissle && speedPhase1 > 0) curveSpeed = speedPhase1;
				selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * curveSpeed;
				Vector3 m1 = Vector3.Lerp(curPos, curvePoint, selfFrameCnt);
				Vector3 m2 = Vector3.Lerp(curvePoint, target, selfFrameCnt);

				float angleFromTwoPosition = GetZangleFromTwoPosition(m1, m2);

				base.transform.position = Vector3.Lerp(m1, m2, selfFrameCnt);
				base.transform.SetEulerAnglesZ(angleFromTwoPosition);
			}
            else
            {
				if (homingTarget != null && homingTarget.gameObject.activeSelf && findTargetCountdown <= 0)
				{
					findTargetCountdown = findTargetDelay;
					float current;
					Vector3 eulerAngles2 = base.transform.eulerAngles;
					current = eulerAngles2.z;
					Vector3 offset = Vector3.zero;
					if (homingTarget.TryGetComponent(out Collider2D collider))
                    {
						offset = collider.offset;
                    }
					float angleFromTwoPosition = GetZangleFromTwoPosition(base.transform.position, homingTarget.position + offset);
					base.transform.SetEulerAnglesZ(angleFromTwoPosition);
				} else if(homingTarget == null || !homingTarget.gameObject.activeSelf)
                {
					base.transform.SetEulerAnglesZ(0);
					if(!isEnemyMissle)homingTarget = FindTargetTransform();
				}
				findTargetCountdown -= UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;

				base.transform.position += base.transform.up.normalized * speedAfterLock * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            }
            /*if (particle != null)
			{
				var main = particle.main;
				if(transform.position.x >= 0)
                {
					main.startRotation = transform.rotation.eulerAngles.z;
				}	
				else 
                {
					main.startRotation = transform.rotation.eulerAngles.z - 360;
				}
			}*/
			yield return 0;
			selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
			{
				for (; pauseTime <= selfTimeCount && selfTimeCount < resumeTime; selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
				{
					yield return 0;
				}
			}
			
		}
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

	private Vector3 FindTarget()
	{
		Vector3 target = new Vector3(0, 100f, 0);
		GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
		if (genObj == null) return target;
		var genEnemy = genObj.GetComponent<GenEnemy>();
		if (genEnemy != null)
		{
			var listEnemies = genEnemy.GetListEnemies();

			var rand = listEnemies.Count - 1 >= 0 ? enemyRandom.Next(0, listEnemies.Count) : -1;
			if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;
		}
		return target;
	}

	private Vector3 FindPlayerTarget()
    {
		Vector3 target = new Vector3(0, 100f, 0);
		if(PlaneController.Instance != null)
        {
			target = PlaneController.Instance.transform.position;
        }
		return target;
    }

	private void ApplySettings()
    {
		var settings = GameServiceManager.Instance.weaponSettings;
		curvePointOffset = settings.missleCurveOffset;
    }

	private Transform FindTargetTransform()
	{
		Transform target = null;
		GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
		if (genObj == null) return target;
		var genEnemy = genObj.GetComponent<GenEnemy>();
		if (genEnemy != null)
		{
			var listEnemies = genEnemy.GetListEnemies();

			var rand = listEnemies.Count - 1 >= 0 ? enemyRandom.Next(0, listEnemies.Count) : -1;
			if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform;
		}
		return target;
	}
}
