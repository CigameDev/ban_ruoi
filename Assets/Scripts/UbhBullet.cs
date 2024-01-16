using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class UbhBullet : UbhMonoBehaviour, IDamager
{
	public float dmgMultiply = 1f;
	public float power;
	public CharacterStatComponent owner;
	public bool _Shooting
	{
		get;
		private set;
	}
	public TrailRenderer trail;
	public TrailRenderer[] trails;
	public event Action bulletStartMove;

	protected virtual void OnEnable()
    {
		trail = GetComponentInChildren<TrailRenderer>();
		trails = GetComponentsInChildren<TrailRenderer>();
    }

	protected virtual void OnDisable()
	{
		StopAllCoroutines();
		base.transform.ResetPosition();
		base.transform.ResetRotation();
		_Shooting = false;
	}

	public void SetOwner(CharacterStatComponent _owner)
    {
		owner = _owner;
    }

	public void Shot(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
	{
		if (!_Shooting)
		{
			_Shooting = true;
			bulletStartMove?.Invoke();
			if (trail != null) trail.Clear();
			for(var i = 0; i < trails.Length; i++)
            {
				trails[i].Clear();
            }
			StartCoroutine(MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove));
		}
	}

	public virtual IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
	{
		if (axisMove == UbhUtil.AXIS.X_AND_Z)
		{
			base.transform.SetEulerAnglesY(0f - angle);
		}
		else
		{
			base.transform.SetEulerAnglesZ(angle);
		}
		float selfFrameCnt = 0f;
		float selfTimeCount = 0f;
		while (true)
		{
			if (homing)
			{
				if (homingTarget != null && 0f < homingAngleSpeed)
				{
					float angleFromTwoPosition = UbhUtil.GetAngleFromTwoPosition(base.transform, homingTarget, axisMove);
					float current;
					if (axisMove == UbhUtil.AXIS.X_AND_Z)
					{
						Vector3 eulerAngles = base.transform.eulerAngles;
						current = 0f - eulerAngles.y;
					}
					else
					{
						Vector3 eulerAngles2 = base.transform.eulerAngles;
						current = eulerAngles2.z;
					}
					float num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition, UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * homingAngleSpeed);
					if (axisMove == UbhUtil.AXIS.X_AND_Z)
					{
						base.transform.SetEulerAnglesY(0f - num);
					}
					else
					{
						base.transform.SetEulerAnglesZ(num);
					}
				}
			}
			else if (wave)
			{
				angle += accelTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
				if (0f < waveSpeed && 0f < waveRangeSize)
				{
					float num2 = angle - waveRangeSize / 2f * Mathf.Sin(selfFrameCnt * waveSpeed / 100f);
					if (axisMove == UbhUtil.AXIS.X_AND_Z)
					{
						base.transform.SetEulerAnglesY(0f - num2);
					}
					else
					{
						base.transform.SetEulerAnglesZ(num2);
					}
				}
				selfFrameCnt += 1f;
			}
			else
			{
				float num3 = accelTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
				if (axisMove == UbhUtil.AXIS.X_AND_Z)
				{
					base.transform.AddEulerAnglesY(0f - num3);
				}
				else
				{
					base.transform.AddEulerAnglesZ(num3);
				}
			}
			speed += accelSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			if (axisMove == UbhUtil.AXIS.X_AND_Z)
			{
				base.transform.position += base.transform.forward.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			}
			else if (base.gameObject.tag.Equals("PlayerBullet") && PlaneController.Instance.isAim)
			{
				GameObject gameObject = GameObject.FindGameObjectWithTag("Enemy");
				if (gameObject != null)
				{
					base.transform.DOLocalRotate(new Vector3(0f, 0f, TinhGoc(base.transform.position, gameObject.transform.position) + 90f), Time.deltaTime);
					base.transform.position = Vector3.Lerp(base.transform.position, gameObject.transform.position, 7.5f / Vector3.Distance(base.transform.position, gameObject.transform.position) * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
				}
				else
				{
					base.transform.position += base.transform.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
				}
			}
			else
			{
				base.transform.position += base.transform.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			}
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

	public float TinhGoc(Vector2 vec2, Vector2 vec1)
	{
		Vector2 to = vec2 - vec1;
		float num = (!(vec2.y < vec1.y)) ? 1f : (-1f);
		return Vector2.Angle(Vector2.right, to) * num;
	}

    public CharacterStatComponent GetOwner()
    {
		return owner;
    }
}
