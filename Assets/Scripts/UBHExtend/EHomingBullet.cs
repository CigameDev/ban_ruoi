using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EHomingBullet : UbhBullet
{
	public bool Left;
	public bool Right;
	public float Return;
	public TrailRenderer trail;
	private Vector3 curvePointOffset;
	
	void Start()
    {
		if (trail != null) trail.enabled = true;
	}

    public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
    {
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
		var curvePoint = base.transform.position + curvePointOffset;
		if (Right)
		{
			curvePoint = base.transform.position + new Vector3(curvePointOffset.x * -1f, curvePointOffset.y, curvePointOffset.z);
		} else
        {
			curvePoint = base.transform.position + curvePointOffset;
		}
		var target = base.transform.position + Vector3.up*4f;
		var curPos = base.transform.position;
		
		while (true)
        {
			speed += accelSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			
			float current;
			Vector3 eulerAngles2 = base.transform.eulerAngles;
			current = eulerAngles2.z;
			float angleFromTwoPosition = GetZangleFromTwoPosition(curvePoint, target);
			float num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition, UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * homingAngleSpeed);
			base.transform.SetEulerAnglesZ(num);
			if (selfFrameCnt < 1f)
            {
				eulerAngles2 = base.transform.eulerAngles;
				current = eulerAngles2.z;
				selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime*2f;
				Vector3 m1 = Vector3.Lerp(curPos, curvePoint, selfFrameCnt);
				Vector3 m2 = Vector3.Lerp(curvePoint, target, selfFrameCnt);
				
				angleFromTwoPosition = GetZangleFromTwoPosition(m1, m2);
				
				num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition, UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * homingAngleSpeed);
				base.transform.position = Vector3.Lerp(m1, m2, selfFrameCnt);
				if (trail != null) trail.enabled = true;
				base.transform.SetEulerAnglesZ(angleFromTwoPosition);
			} else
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

	public void SetDirectionRight(bool right)
    {
		Right = right;
    }

	public void UpdateCurvePoint(Vector3 offset)
    {
		curvePointOffset = offset;

	}

    private void OnEnable()
    {
		//if (trail != null) trail.enabled = true;
	}

    protected override void OnDisable()
    {
		if (trail != null) trail.enabled = false;
		base.OnDisable();
    }
}
