using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	public class BulletCtrlTarget : BulletController, IReceiveTarget
	{
        private Vector3 target;
        private UbhBullet ubhBullet;
        private bool isArrived;
        public UnityEvent eventOnArrived;
        public MMF_Player fbStartTravel;
        public MMF_Player fbArrived;
        private Vector3 _lastPos;


        public UbhBullet Bullet
        {
            get
            {
                if (ubhBullet == null)
                {
                    ubhBullet = GetComponent<UbhBullet>();
                }

                return ubhBullet;
            }
        }

        protected virtual void OnDisable()
        {
            Debug.Log("wtf");
            StopAllCoroutines();
        }

        public void SetTarget(Vector3 memoryPos)
        {
            isArrived = false;
            target = memoryPos;
            Debug.Log("MonoBehaviorEventUtils SetTarget");
            fbStartTravel?.ResetFeedbacks();
            fbStartTravel?.PlayFeedbacks();
            // transform.DOMove(target, speed);
            StartCoroutine(WaitForArrived());
        }

        private IEnumerator WaitForArrived()
        {
            _lastPos = transform.position;
            while (true)
            {
                // Debug.DrawLine(transform.position, target, Color.green, Time.deltaTime);
                float distance = Vector3.SqrMagnitude(transform.position - target) ;
                if (distance <= 0.1f)
                {
                    OnArrived();
                    yield break;
                }
                _lastPos = transform.position;

                yield return new WaitForFixedUpdate();
            }
        }

        private bool IsOverTarget()
        {
            var prevV = target - _lastPos;
            var curV = target - transform.position;
            float dotProduct = Vector3.Dot(prevV, curV);

            // Kiểm tra xem hai vector có cùng hướng hay không
            if (Mathf.Approximately(dotProduct, Vector3.Magnitude(prevV) * Vector3.Magnitude(curV)))
            {
                // Debug.Log("Hai vector cùng hướng.");
                return false;
            }
            else
            {
                // Debug.Log("Hai vector không cùng hướng.");
                return true;
            }

        }


        private void OnArrived()
        {
            Debug.Log($"OnArrived {GetInstanceID()} ");
            StopAllCoroutines();
            Bullet.StopAllCoroutines();
            fbArrived?.PlayFeedbacks();
            GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            GetComponent<Rigidbody2D>().angularVelocity = 0f;
            eventOnArrived?.Invoke();
        }

        public void ReleaseBullet()
        {
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(gameObject);
        }
	}
	
}