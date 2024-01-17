using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class ChakramBullet : UbhBullet
    {
        public UnityAction OnReflect;
        private MemoryDataMove _memoryDataMove;
        public string debugId;

        private void Update()
        {
            if (debugId == "test")
            {
                var stop = true;
            }
        }

        private  float _timeStartMove;

        public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn,
            bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        {
            _timeStartMove = Time.time;
            _memoryDataMove = new MemoryDataMove()
            {
                speed = speed,
                angle = angle,
                accelSpeed = accelSpeed,
                accelTurn = accelTurn,
                homing = homing,
                homingTarget = homingTarget,
                homingAngleSpeed = homingAngleSpeed,
                wave = wave,
                waveSpeed = waveSpeed,
                waveRangeSize = waveRangeSize,
                pauseAndResume = pauseAndResume,
                pauseTime = pauseTime,
                resumeTime = resumeTime,
                axisMove = axisMove,
            };


            return base.MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<ReflectEdgeController>(out _))
            {
                _memoryDataMove.speed += _memoryDataMove.accelSpeed * (Time.time - _timeStartMove);
                StopCoroutine(_moveCoroutine);

                Vector2 direction = transform.up;

                Debug.DrawLine(transform.position, transform.position + (Vector3)(direction.normalized * 10f),
                    Color.red, 10f);
                RaycastHit2D hit =
                    Physics2D.Raycast(transform.position, direction, 5f);

                if (hit.collider != null)
                {
                    Vector2 reflection = Vector2.Reflect(direction, hit.normal);
                    Debug.DrawLine(hit.point, hit.point + hit.normal.normalized * 10f, Color.green, 10f);
                    Debug.DrawLine(transform.position, transform.position + (Vector3)reflection.normalized * 10f,
                        Color.blue, 10f);

                    float angle = Vector2.SignedAngle(direction, reflection);

                    transform.AddEulerAnglesZ(angle);
                    _memoryDataMove.angle = transform.localRotation.eulerAngles.z;
                    _moveCoroutine = StartCoroutine(_memoryDataMove.IssueNewMove(this));
                }

                OnReflect?.Invoke();
                // Debug.Break();

                // transform.AddEulerAnglesZ(transform.position.x < 0? -90 : 90);
                // _memoryDataMove.angle = transform.localRotation.eulerAngles.z;
                // Debug.Log($"Reflect {_memoryDataMove.angle}");
                // _moveCoroutine = StartCoroutine(_memoryDataMove.IssueNewMove(this));
            }
        }
    }

    [System.Serializable]
    public class MemoryDataMove
    {
        public float speed;
        public float angle;
        public float accelSpeed;
        public float accelTurn;
        public bool homing;
        public Transform homingTarget;
        public float homingAngleSpeed;
        public bool wave;
        public float waveSpeed;
        public float waveRangeSize;
        public bool pauseAndResume;
        public float pauseTime;
        public float resumeTime;
        public UbhUtil.AXIS axisMove;

        public IEnumerator IssueNewMove(UbhBullet bullet)
        {
            return bullet.MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed,
                wave,
                waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
        }
    }
}