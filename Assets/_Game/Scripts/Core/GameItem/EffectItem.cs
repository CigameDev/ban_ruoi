using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu(menuName = "Game Item SO/Effect Item", fileName = "EffectItem.asset")]
    public class EffectItem : BaseAbstractItem
    {
        public bool singleton;
        public bool isStackable;
        [SerializeReference]
        public IEffectController effectController;
    }

    public interface IEffectController
    {
        public void InitEffect(ReceiveEffect receiveEffect,EffectItem effectItem);
        public bool DoStack(EffectInstance effectInstance);
        public IEffectController Clone();

        public void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target);
    }
 
    public abstract class EffectController<T> : IEffectController where T : IEffectController,new()
    {
        private EffectItem _effectItem;
        private ReceiveEffect _receiveEffect;
        public virtual void InitEffect(ReceiveEffect receiveEffect,EffectItem effectItem)
        {
            _effectItem = effectItem;
            _receiveEffect = receiveEffect;
            // if(effectItem.)
        }

        public abstract bool DoStack(EffectInstance effectInstance);

        public virtual IEffectController Clone()
        {
            var clone = new T();
            return clone;
        }

        public virtual void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target) { }
    }

    [System.Serializable]
    public class EffectModifyPlaneStats : EffectController<EffectModifyPlaneStats>
    {
        public StatType targetStats;
        public override bool DoStack(EffectInstance effectInstance)
        {
            return false;
        }
        public List<StatModifier> listStatModifiers;
    }

    [System.Serializable]
    public class EffectDamageOverTime : EffectController<EffectDamageOverTime>
    {
        public int channel;
        public float duration;
        public List<StatModifier> statModifiers;
        public GameObject damageOverTimePrefab;
        public DamageOverTimeBehaviour damageOverTimeBehaviour;
        public GameObject prefabVfx;

        public override bool DoStack(EffectInstance effectInstance)
        {
            var eff = (EffectDamageOverTime)effectInstance.effectController;
            if (eff.channel == channel)
            {
                return true;
            }
            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectDamageOverTime)base.Clone();
            clone.channel = channel;
            clone.duration = duration;
            clone.statModifiers = statModifiers;
            clone.damageOverTimePrefab = damageOverTimePrefab;
            return clone;
        }

        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            if (damageOverTimeBehaviour != null)
            {
                damageOverTimeBehaviour.ResetCD(this,source, target);
            }
            else
            {
                var obj = damageOverTimePrefab.Spawn();
                damageOverTimeBehaviour = obj.GetComponent<DamageOverTimeBehaviour>();
                damageOverTimeBehaviour.ResetCD(this,source, target);
            }
        }
    }

    [System.Serializable]
    public class EffectFireRocket : EffectController<EffectModifyPlaneStats>
    {
        public UbhShotCtrl rocketShotCtrl;
        public bool hasRocket;

        public override bool DoStack(EffectInstance effectInstance)
        {
            throw new System.NotImplementedException();
        }
    }
    
}