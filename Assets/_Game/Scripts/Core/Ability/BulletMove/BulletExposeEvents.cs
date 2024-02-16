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
        public MMF_Player fbOnDeath;

        private void OnEnable()
        {
            Bullet.OnShot += OnBulletShot;
            Bullet.OnEndLife += OnBulletEndLife;
            RegisterBulletMoveEvent();
        }

        private void OnDisable()
        {
            UnRegisterBulletMoveEvent();
            Bullet.OnShot -= OnBulletShot;
            Bullet.OnEndLife -= OnBulletEndLife;
        }

        private void RegisterBulletMoveEvent()
        {
            Bullet.bulletStartMove += OnStartMove;
            if (Bullet.bulletMoveCtrl != null)
            {
                Bullet.bulletMoveCtrl.RegisterMoveArrived(OnMoveArrived);
            }
        }
        private void UnRegisterBulletMoveEvent()
        {
            Bullet.bulletStartMove -= OnStartMove;
            if (Bullet.bulletMoveCtrl != null)
            {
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

        private void OnBulletEndLife()
        {
            if (fbOnDeath != null)
            {
                fbOnDeath.PlayFeedbacks();
            }
        }
    }
}