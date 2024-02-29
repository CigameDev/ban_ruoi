using System;
using System.Collections;
using System.Collections.Generic;
using EasyLayoutNS;
using MEC;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class DeathCircleBullet : UbhBullet, IKnownShooter
    {
        public float delayRotate = 1f;
        public float speedMoveOut = 1f;
        public float speedMoveRotate = 180f;
        private UbhBaseShot _shooter;


        private Vector3 _startPoint;
        public bool localSpace = false;
        private Transform _originParent;

        public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn,
            bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        {
            OnShot?.Invoke();
            if (localSpace)
            {
                _originParent = transform.parent;
                transform.SetParent(_shooter.transform);
                _startPoint = Vector3.zero;
            }
            else
            {
                _startPoint = transform.position;
            }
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
                if (selfTimeCount >= delayRotate)
                {
                    StartCoroutine(MoveCircle());
                    yield break;
                }

                if (homing)
                {
                    if (homingTarget != null && 0f < homingAngleSpeed)
                    {
                        float angleFromTwoPosition =
                            UbhUtil.GetAngleFromTwoPosition(base.transform, homingTarget, axisMove);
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

                        float num = Mathf.MoveTowardsAngle(current, angleFromTwoPosition,
                            UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime * homingAngleSpeed);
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
                    if (selfTimeCount <= delayRotate)
                    {
                        num3 = 0;
                    }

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
                    base.transform.position += base.transform.forward.normalized *
                                               (speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }
                else
                {
                    base.transform.position += base.transform.up.normalized *
                                               (speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime);
                }

                yield return 0;
                selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
                if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
                {
                    for (;
                         pauseTime <= selfTimeCount && selfTimeCount < resumeTime;
                         selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
                    {
                        yield return 0;
                    }
                }
            }
        }

        protected override void OnDisable()
        {
            if (localSpace)
            {
                Timing.CallDelayed(0, Segment.EndOfFrame, () =>
                {
                    transform.SetParent(_originParent);
                });
            }
            base.OnDisable();
        }

        private IEnumerator MoveCircle()
        {
            while (true)
            {
                var curPosVector = transform.localPosition - _startPoint;
                var nextPos = curPosVector + curPosVector.normalized * (speedMoveOut * Time.fixedDeltaTime);
                nextPos = Quaternion.Euler(0f, 0f, speedMoveRotate * Time.fixedDeltaTime) * nextPos;
                transform.localPosition = _startPoint + nextPos;
                yield return new WaitForFixedUpdate();
            }
        }


        public void SetShooter(UbhBaseShot shot)
        {
            _shooter = shot;
        }
    }

    [System.Serializable]
    public class PlayerSupplyPos : ISupplyPosition
    {
        public Vector3 GetPosition()
        {
            return PlaneController.Instance.transform.position;
        }

        public bool IsHasValidPosition()
        {
            return PlaneController.Instance != null;
        }

        public void RegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public void UnRegisterOnStopSupply(UnityAction onStopSupply)
        {
        }

        public bool RefreshSupply()
        {
            return false;
        }
    }

    public interface IKnownShooter
    {
        public void SetShooter(UbhBaseShot shot);
    }
}