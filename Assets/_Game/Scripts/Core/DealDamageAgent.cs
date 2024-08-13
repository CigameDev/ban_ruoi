using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class DealDamageAgent : MonoBehaviour, IBulletDealDamage, IDamager, IBullet
    {
        public UbhBullet bullet;
        public DealDamageAgent damageAgent;


        public IBullet ActualDamage => (IBullet)bullet ?? damageAgent;

        private void OnTriggerEnter2D(Collider2D other)
        {
        }

        private void SetSourceBullet()
        {
            if (bullet != null) bullet.SetAgentSource(this);
        }
        private void ClearSourceBullet()
        {
            if (bullet != null) bullet.ClearAgentSource(this);
        }
        public void HitTarget(IBulletTarget bulletTarget)
        {
            ActualDamage.HitTarget(bulletTarget);
        }

        public bool IsDmgOnImpact(IBulletTarget bulletTarget)
        {
            return ActualDamage.IsDmgOnImpact(bulletTarget);
        }

        public void HitTargetBefore(IBulletTarget bulletTarget)
        {
            ActualDamage.HitTargetBefore(bulletTarget);
        }

        public bool IsCanHit(IBulletTarget bulletTarget)
        {
            SetSourceBullet();
            return ActualDamage.IsCanHit(bulletTarget);
        }

        public DamageCalculator.DamageResult VerifyDamage(DamageCalculator.DamageResult damageResult, IBulletTarget bulletTarget)
        {
            // return ActualDamage.VerifyDamage(damageResult);
            return null;
        }

        public DamageCalculator.DamageResult VerifyDamage(DamageCalculator.DamageResult damageResult)
        {
            // return ActualDamage.VerifyDamage(damageResult);
            return null;
        }
        public void OnTriggerExit2D(Collider2D other)
        {
            ActualDamage?.OnTriggerExit2D(other);
        }

        public void OnTriggerStay2D(Collider2D other)
        {
            ActualDamage?.OnTriggerStay2D(other);
        }


        public CharacterStatComponent GetOwner()
        {
            return ActualDamage?.GetOwner();
        }

        public void SetOwner(CharacterStatComponent characterStatComponent)
        {
            Debug.Log("Deal Damage agent should not receive owner");
        }

        public void Recycle()
        {
            Recycle(false);
        }

        public void Recycle(bool force)
        {
            ActualDamage?.Recycle(force);
        }
    }

    public interface IBullet
    {
        void HitTarget(IBulletTarget bulletTarget);
        bool IsDmgOnImpact(IBulletTarget bulletTarget);
        void HitTargetBefore(IBulletTarget bulletTarget);
        bool IsCanHit(IBulletTarget bulletTarget);
        void OnTriggerExit2D(Collider2D other);
        CharacterStatComponent GetOwner();

        void Recycle(bool force);
        void OnTriggerStay2D(Collider2D other);
    }
}