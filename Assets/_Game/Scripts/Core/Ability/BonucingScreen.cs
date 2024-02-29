using System;
using System.Collections;
using System.Collections.Generic;
using MEC;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace SpaceShip.Core
{
    public class BonucingScreen : MonoBehaviour
    {
        public Transform mainTransform;
        public UnityEvent OnReflect;
        public int maxTime = 1;
        private int _currentTime = 0;
        private Vector3 _originOffset;
        public Vector3 offsetCast;

        private void Awake()
        {
            _originOffset = transform.position - MainTransform.position;
        }

        private void OnEnable()
        {
            _currentTime = 0;
        }

        private void OnDisable()
        {
            Debug.Log("BonucingScreen OnDisable");
        }

        public Transform MainTransform
        {
            get
            {
                if (mainTransform == null)
                {
                    mainTransform = gameObject.transform;
                }

                return mainTransform;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<ReflectEdgeController>(out _))
            {
                if (_currentTime >= maxTime) return;
                var position = MainTransform.position;
                var bonucingTransform = transform;
                Vector2 direction = bonucingTransform.up;

                RaycastHit2D[] hits =
                    Physics2D.RaycastAll(bonucingTransform.position + transform.rotation * offsetCast, direction, 1f);

                foreach (var hit in hits)
                {
                    if (hit.collider != other) continue;
                    if (hit.collider != null)
                    {
                        var offsetHit = Vector2.SqrMagnitude(hit.point - (Vector2)transform.position);
                        Vector2 reflection = Vector2.Reflect(direction, hit.normal).normalized;
                        var newPoint = hit.point + reflection * Mathf.Abs(offsetHit);
                        Debug.DrawLine(bonucingTransform.position,
                            (Vector2)bonucingTransform.position + direction * 10f,
                            Color.red, 10f);
                        Debug.DrawLine(hit.point, hit.point + hit.normal.normalized * 10f, Color.green, 10f);
                        Debug.DrawLine(hit.point,
                            hit.point + reflection * 8f,
                            Color.blue, 10f);

                        float angle = Vector2.SignedAngle(direction, reflection);

                        var offsetByDirection = Quaternion.Euler(0f, 0f, angle) * _originOffset;
                        Debug.DrawLine(newPoint, newPoint + Vector2.up * 10f, Color.magenta, 10f);
                        MainTransform.transform.position = newPoint - reflection * Vector2.SqrMagnitude(_originOffset);
                        Debug.DrawLine(MainTransform.position, (Vector2)MainTransform.position + Vector2.up * 10f,
                            Color.magenta, 10f);
                        float newAngle = Vector2.SignedAngle(Vector2.up, newPoint - (Vector2)MainTransform.position);

                        MainTransform.SetEulerAnglesZ(newAngle);
                        // Debug.Log("Bonucing Change");
                        Debug.DrawLine(MainTransform.position, MainTransform.position + MainTransform.up * 2f,
                            Color.yellow, 10f);
                        // Timing.CallDelayed(0f, Segment.LateUpdate, () => { Debug.Break(); });
                    }
                }


                _currentTime++;
                OnReflect?.Invoke();
                // Debug.Break();

                // transform.AddEulerAnglesZ(transform.position.x < 0? -90 : 90);
                // _memoryDataMove.angle = transform.localRotation.eulerAngles.z;
                // Debug.Log($"Reflect {_memoryDataMove.angle}");
                // _moveCoroutine = StartCoroutine(_memoryDataMove.IssueNewMove(this));
            }
        }


        private void OnTriggerEnter2DTest(Collider2D other)
        {
            if (other.TryGetComponent<ReflectEdgeController>(out _))
            {
                if (_currentTime >= maxTime) return;
                var position = MainTransform.position;
                var bonucingTransform = transform;
                Vector2 direction = bonucingTransform.up;

                RaycastHit2D[] hits =
                    Physics2D.RaycastAll(bonucingTransform.position, direction, 5f);

                foreach (var hit in hits)
                {
                    if (hit.collider != other) continue;
                    if (hit.collider != null)
                    {
                        var offsetHit = Vector2.SqrMagnitude(hit.point - (Vector2)transform.position);
                        Vector2 reflection = Vector2.Reflect(direction, hit.normal).normalized;
                        var newPoint = hit.point + reflection * Mathf.Abs(offsetHit);
                        Debug.DrawLine(bonucingTransform.position,
                            (Vector2)bonucingTransform.position + direction * 10f,
                            Color.red, 10f);
                        Debug.DrawLine(hit.point, hit.point + hit.normal.normalized * 10f, Color.green, 10f);
                        Debug.DrawLine(hit.point,
                            hit.point + reflection * 10f,
                            Color.blue, 10f);

                        float angle = Vector2.SignedAngle(direction, reflection);

                        var offsetByDirection = Quaternion.Euler(0f, 0f, angle) * _originOffset;
                        Debug.DrawLine(newPoint, newPoint + Vector2.up * 10f, Color.magenta, 10f);
                        MainTransform.transform.position = newPoint - reflection * Vector2.SqrMagnitude(_originOffset);
                        Debug.DrawLine(MainTransform.position, (Vector2)MainTransform.position + Vector2.up * 10f,
                            Color.magenta, 10f);
                        float newAngle = Vector2.SignedAngle(Vector2.up, newPoint - (Vector2)MainTransform.position);


                        MainTransform.SetEulerAnglesZ(newAngle);
                        Timing.CallDelayed(0f, Segment.LateUpdate, () => { Debug.Break(); });
                    }
                }


                _currentTime++;
                OnReflect?.Invoke();
                // Debug.Break();

                // transform.AddEulerAnglesZ(transform.position.x < 0? -90 : 90);
                // _memoryDataMove.angle = transform.localRotation.eulerAngles.z;
                // Debug.Log($"Reflect {_memoryDataMove.angle}");
                // _moveCoroutine = StartCoroutine(_memoryDataMove.IssueNewMove(this));
            }
        }
    }
}