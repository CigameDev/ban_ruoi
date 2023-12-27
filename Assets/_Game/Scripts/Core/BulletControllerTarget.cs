using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BulletControllerTarget : BulletController, IReceiveTarget
    {
        private Vector3 target;
        private UbhBullet ubhBullet;
        private bool isArrived;
        public UnityEvent eventOnArrived;
        public float speed;
        public MMF_Player fbStartTravel;
        public MMF_Player fbArrived;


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
            fbStartTravel?.PlayFeedbacks();
            // transform.DOMove(target, speed);
            StartCoroutine(WaitForArrived());
        }

        private IEnumerator WaitForArrived()
        {
            while (true)
            {
                Debug.DrawLine(transform.position, target, Color.green, Time.deltaTime);
                if (Vector2.Distance(transform.position, target) <= 0.1f)
                {
                    OnArrived();
                    yield break;
                }

                yield return new WaitForEndOfFrame();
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
        
        
    }
}