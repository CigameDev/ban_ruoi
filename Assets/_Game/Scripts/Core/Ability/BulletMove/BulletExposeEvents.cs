using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BulletExposeEvents : MonoBehaviour
    {
        private UbhBullet ubhBullet;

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

        public UnityEvent eventOnShot;
        public MMF_Player fbStartTravel;
        public MMF_Player fbArrived;

        private void OnEnable()
        {
            Bullet.OnShot += OnBulletShot;
            RegisterBulletMoveEvent();
        }

        private void OnDisable()
        {
            UnRegisterBulletMoveEvent();
            Bullet.OnShot -= OnBulletShot;
        }

        private void RegisterBulletMoveEvent()
        {
            if (Bullet.bulletMoveCtrl != null)
            {
                Bullet.bulletMoveCtrl.RegisterStartMove(OnStartMove);
                Bullet.bulletMoveCtrl.RegisterMoveArrived(OnMoveArrived);
            }
        }
        private void UnRegisterBulletMoveEvent()
        {
            if (Bullet.bulletMoveCtrl != null)
            {
                Bullet.bulletMoveCtrl.UnRegisterStartMove(OnStartMove);
                Bullet.bulletMoveCtrl.UnRegisterMoveArrived(OnMoveArrived);
            }
        }
        private void OnStartMove()
        {
            if (fbStartTravel != null) fbStartTravel.PlayFeedbacks();
        }

        private void OnMoveArrived()
        {
            if (fbArrived != null) fbArrived.PlayFeedbacks();
        }


        private void OnBulletShot()
        {
            eventOnShot?.Invoke();
        }

    }
}