using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BouncingScreenCircle : BaseBouncingBehavior
    {
        public Vector3 offsetCast;
        public Collider2D detectBouncingCollider;
        private float draw;

        private Vector2 _lastPos;
        private void Update()
        {
            // if (draw > 0)
            // {
            //     Debug.DrawLine(_lastPos,transform.position,Color.white,3f);
            //     draw -= Time.deltaTime;
            // }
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
            // Debug.Log($"Bouncing OnTriggerEnter2D {GetInstanceID()} collider {other.gameObject.name}");
            if (other.TryGetComponent<ReflectEdgeController>(out _))
            {
                // Debug.Log($"Bouncing OnTriggerEnter2D 2 {GetInstanceID()} collider {other.gameObject.name}");
                if (maxTime > 0 && _currentTime >= maxTime) return;
                var position = MainTransform.position;
                var bonucingTransform = transform;
                Vector2 direction = bonucingTransform.up;
                
                
                RaycastHit2D[] hits =
                    Physics2D.RaycastAll(bonucingTransform.position + transform.rotation * offsetCast, direction, 10f);

                foreach (var hit in hits)
                {
                    if (hit.collider != other) continue;
                    if (hit.collider != null)
                    {
                        
                        // var hitContact = other.ClosestPoint(transform.position);
                        var hitContact = hit.point;
                        
                        var offsetHit = Vector2.SqrMagnitude(hitContact - (Vector2)transform.position);
                        Vector2 reflection = Vector2.Reflect(direction, hit.normal).normalized;
                        var newPoint = hitContact + reflection * Mathf.Abs(offsetHit);
                        /*Debug.DrawLine(bonucingTransform.position,
                            (Vector2)bonucingTransform.position + direction * 10f,
                            Color.red, 10f);
                        Debug.DrawLine(hitContact, hitContact + hit.normal.normalized * 10f, Color.green, 10f);
                        Debug.DrawLine(hitContact,
                            hitContact + reflection * 8f,
                            Color.blue, 10f);*/

                        float angle = Vector2.SignedAngle(Vector2.up, reflection);
                        // Debug.Log($"Bouncing Angle {GetInstanceID()} {angle}");

                        MainTransform.SetEulerAnglesZ(angle);

                        // var offsetByDirection = Quaternion.Euler(0f, 0f, angle) * _originOffset;
                        // Debug.DrawLine(newPoint, newPoint + Vector2.up * 10f, Color.magenta, 10f);
                        // MainTransform.transform.position = newPoint - reflection * Vector2.SqrMagnitude(_originOffset);
                        // Debug.DrawLine(MainTransform.position, (Vector2)MainTransform.position + Vector2.up * 10f,
                        //     Color.magenta, 10f);
                        // float newAngle = Vector2.SignedAngle(Vector2.up, newPoint - (Vector2)MainTransform.position);
                        // // Debug.Log("Bonucing Change");
                        // Debug.DrawLine(MainTransform.position, MainTransform.position + MainTransform.up * 2f,
                        //     Color.yellow, 10f);
                        // Timing.CallDelayed(0f, Segment.LateUpdate, () => { Debug.Break(); });
                    }
                }


                _currentTime++;
                OnReflect?.Invoke();

                draw = 3f;
                _lastPos = transform.position;
                // Debug.Break();

                // transform.AddEulerAnglesZ(transform.position.x < 0? -90 : 90);
                // _memoryDataMove.angle = transform.localRotation.eulerAngles.z;
                // Debug.Log($"Reflect {_memoryDataMove.angle}");
                // _moveCoroutine = StartCoroutine(_memoryDataMove.IssueNewMove(this));
            }
        }
    }

}