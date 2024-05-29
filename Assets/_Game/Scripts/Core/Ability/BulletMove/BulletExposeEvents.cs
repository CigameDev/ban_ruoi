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
        public MMF_Player fbMoveBegin;
        public MMF_Player fbArrived;
        public MMF_Player fbOnDeath;
        public MMF_Player fbOnAttack;
        public MMF_Player fbOnLifeBelowZero;

        private void OnEnable()
        {
            Bullet.OnShot += OnBulletShot;
            Bullet.OnEndLife += OnBulletEndLife;
            Bullet.OnAttack += OnAttack;
            Bullet.OnLifeHealthBelowZero += OnLifeBelowZero;
            RegisterBulletMoveEvent();
        }


        private void OnDisable()
        {
            UnRegisterBulletMoveEvent();
            Bullet.OnShot -= OnBulletShot;
            Bullet.OnEndLife -= OnBulletEndLife;
            Bullet.OnAttack -= OnAttack;
            Bullet.OnLifeHealthBelowZero -= OnLifeBelowZero;
            Bullet.bulletStartMove -= BulletBeforeMove;
        }

        private void RegisterBulletMoveEvent()
        {
            Bullet.bulletStartMove += BulletBeforeMove;
            // if (Bullet.bulletMoveCtrl != null)
            // {
            //     Bullet.bulletMoveCtrl.RegisterMoveArrived(OnMoveArrived);
            //     Bullet.bulletMoveCtrl.RegisterStartMove(OnStartMove);
            //     Bullet.bulletMoveCtrl.RegisterMoveBegin(OnMoveBegin);
            // }
            // else
            // {
            //     Bullet.bulletStartMove += OnStartMove;
            // }
        }

        private void BulletBeforeMove()
        {
            if (Bullet.bulletMoveCtrl != null)
            {
                Bullet.bulletMoveCtrl.RegisterMoveArrived(OnMoveArrived);
                Bullet.bulletMoveCtrl.RegisterStartMove(OnStartMove);
                Bullet.bulletMoveCtrl.RegisterMoveBegin(OnMoveBegin);
            }
            else
            {
                OnStartMove();
            }
        }


        private void UnRegisterBulletMoveEvent()
        {
            if (Bullet.bulletMoveCtrl != null)
            {
                Bullet.bulletMoveCtrl.UnRegisterMoveArrived(OnMoveArrived);
                Bullet.bulletMoveCtrl.UnRegisterStartMove(OnStartMove);
                Bullet.bulletMoveCtrl.UnRegisterMoveBegin(OnMoveBegin);
            }
            // else
            // {
            //     Bullet.bulletStartMove -= OnStartMove;
            // }
        }
        private void OnStartMove()
        {
            if (fbStartTravel != null) fbStartTravel.PlayFeedbacks();
        }
        
        private void OnMoveBegin()
        {
            if (fbMoveBegin != null) fbMoveBegin.PlayFeedbacks();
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

        private void OnAttack(Vector3 targetPos)
        {
            if (fbOnAttack != null)
            {
                //maybe add mechanic calculate impact point
                fbOnAttack.PlayFeedbacks(targetPos);
            }
        }
        
        
        private void OnLifeBelowZero()
        {
            if (fbOnLifeBelowZero != null)
            {
                fbOnLifeBelowZero.PlayFeedbacks();
            }
        }
    }
}