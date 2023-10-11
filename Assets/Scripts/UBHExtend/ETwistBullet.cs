using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ETwistBullet : UbhBullet
{
	public bool Left;
	public bool Right;
	public float Return;

	void Start()
    {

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
		float selfFrameCnt = 0f;
		float selfTimeCount = 0f;
        while (true)
        {
            angle += accelTurn * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            if (0f < waveSpeed && 0f < waveRangeSize)
            {
                float num2 = (float)(angle - waveRangeSize / 2f * System.Math.Sin(selfFrameCnt * waveSpeed * 6f));
                if (Left) num2 = (float)(angle + waveRangeSize / 2f * System.Math.Sin(selfFrameCnt * waveSpeed * 6f));
                if (axisMove == UbhUtil.AXIS.X_AND_Z)
                {
                    base.transform.SetEulerAnglesY(0f - num2);
                }
                else
                {
                    base.transform.SetEulerAnglesZ(num2);
                }
            }
            selfFrameCnt += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            speed += accelSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
            if (axisMove == UbhUtil.AXIS.X_AND_Z)
            {
                base.transform.position += base.transform.forward.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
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
}
