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
    }

    [System.Serializable]
    public class EffectModifyPlaneStats : EffectController<EffectModifyPlaneStats>
    {
        public StatType targetStats;
        public override bool DoStack(EffectInstance effectInstance)
        {
            return false;
        }
    }

    [System.Serializable]
    public class EffectDamageOverTime : EffectController<EffectModifyPlaneStats>
    {
        public int channel;
        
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
            return clone;
        }
        public List<StatModifier> listStatModifiers;
    }

    [System.Serializable]
    public class EffectFireRocket : EffectController<EffectModifyPlaneStats>
    {
        public UbhShotCtrl rocketShotCtrl;
        public bool hasRocket;
    }
    
}