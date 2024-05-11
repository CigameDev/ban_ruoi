using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EBTBullet : UbhBullet, IDamager
{
	public float _speed;
	public float _angle;
	public Vector3 startPos;
	public BulletTrajectory_SO bulletTrajectory;
	public UnityEvent OnStartTrajectory;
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
		startPos = transform.position;
		_speed = speed;
		_angle = angle;
		OnStartTrajectory?.Invoke();
		foreach(BulletTrajectory trajectory in bulletTrajectory.listTrajectories)
        {
			
			while (true) {

				Vector3 myAngles = transform.rotation.eulerAngles;
				Quaternion newRotation = transform.rotation;
				if (trajectory.turningSpeed != 0)
				{
					float addAngle = trajectory.turningSpeed * Time.deltaTime;
					//transform.AddEulerAnglesZ(angle);
					_angle = myAngles.z + addAngle;
					newRotation = Quaternion.Euler(myAngles.x, myAngles.y, _angle);
					if (Mathf.Abs(Mathf.DeltaAngle(_angle, angle)) >= trajectory.targetAngle) break;
				}
				Vector3 newPosition = transform.position;
				if (trajectory.maxDistance > 0)
				{
					var distance = Vector3.Distance(startPos, transform.position);
					
					if (distance < trajectory.maxDistance)
					{
						//transform.position += base.transform.up.normalized * trajectory.moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
						newPosition = base.transform.position + (base.transform.up * (trajectory.moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime));
					}
					else
					{
						break;
					}
					
					
				} else
                {
					newPosition = base.transform.position + (base.transform.up * (trajectory.moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime));
				}
				transform.SetPositionAndRotation(newPosition, newRotation);
				yield return 0;
			}
			if (trajectory.waitAfterReach > 0) yield return new WaitForSeconds(trajectory.waitAfterReach);
			yield return 0;
		}
	}

}
