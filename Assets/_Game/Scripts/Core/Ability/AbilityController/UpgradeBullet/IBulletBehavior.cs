using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    /// <summary>
    /// interface register bullet behavior
    /// </summary>
    public interface IBulletBehavior
    {
        bool IsAutoDestroy();
        void Init(UbhBullet bullet);
        void Active();
        void DeActive();

        void OnDestroy();

        IBulletBehavior Clone();
    }

    public interface IBulletCustomDamageEnemy
    {
        public void OnForgetTarget(IBulletTarget bulletTarget);
        DamageCalculator.DamageResult ModifyDamage(DamageCalculator.DamageResult damageResult,
            IBulletTarget bulletTarget);
    }

    [System.Serializable]
    public abstract class BaseBulletBehavior<T> : IBulletBehavior where T : BaseBulletBehavior<T>, new()
    {
        protected UbhBullet _bullet;
        public bool autoDestroy = true;

        public bool IsAutoDestroy()
        {
            return autoDestroy;
        }

        public virtual void Init(UbhBullet bullet)
        {
            _bullet = bullet;
        }

        public void Active()
        {
            OnActive();
        }

        protected abstract void OnActive();

        public void DeActive()
        {
            OnDeActive();
        }

        public virtual void OnDestroy()
        {
            //should clean if need when bullet get destroy
        }

        protected abstract void OnDeActive();

        public virtual IBulletBehavior Clone()
        {
            var clone = new T();
            clone.autoDestroy = autoDestroy;
            return clone;
        }
    }

    [System.Serializable]
    public class IncreaseDmgOverTime : BaseBulletBehavior<IncreaseDmgOverTime>, IBulletCustomDamageEnemy
    {
        private Dictionary<IBulletTarget, int> _memoryTarget;
        public ValueModified addDamage;
        public int maxStack = 5;

        protected override void OnActive()
        {
            _memoryTarget = new Dictionary<IBulletTarget, int>();
        }

        protected override void OnDeActive()
        {
            _memoryTarget.Clear();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (IncreaseDmgOverTime) base.Clone();
            clone.addDamage = addDamage.Clone();
            clone.maxStack = maxStack;
            return clone;
        }

        public void OnForgetTarget(IBulletTarget bulletTarget)
        {
            var charStats = (bulletTarget as DamageCollider).charStats;
            var c = _memoryTarget.Keys.Count;
            _memoryTarget.Remove(bulletTarget);
        }

        public DamageCalculator.DamageResult ModifyDamage(DamageCalculator.DamageResult damageResult,
            IBulletTarget bulletTarget)
        {
            if (damageResult.target == null) return damageResult;
            _memoryTarget.TryAdd(bulletTarget, 0);
            var stack = Mathf.Min(maxStack, _memoryTarget[bulletTarget]);
            float baseDmg = damageResult.damageAmount;
            for (int i = 1; i <= stack; i++)
            {
                baseDmg += addDamage.GetValue(baseDmg);
            }

            damageResult.damageAmount = baseDmg;
            _memoryTarget[bulletTarget]++;
            // Debug.Log($"Mod Damage {_memoryTarget[damageResult.target]}");
            return damageResult;
        }
    }
}