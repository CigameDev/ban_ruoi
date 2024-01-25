using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu(menuName = "Game Item SO/Effect Item", fileName = "EffectItem.asset")]
    public class EffectItem : BaseAbstractItem
    {
        public bool singleton;
        [SerializeReference]
        public IEffectController effectController;
    }

    public interface IEffectController
    {
        
    }
 
    public abstract class EffectController<T> : IEffectController where T : new()
    {
    }

    [System.Serializable]
    public class EffectModifyPlaneStats : EffectController<EffectModifyPlaneStats>
    {
        public StatType targetStats;
    }

    [System.Serializable]
    public class EffectDamageOverTime : EffectController<EffectModifyPlaneStats>,IEffectStackable
    {
        public int channel;
        public bool DoStack(EffectInstance effectInstance)
        {
            var eff = (EffectDamageOverTime)effectInstance.effectController;
            if (eff.channel == channel)
            {
                
                return true;
            }

            return false;
        }
    }
    
    public interface IEffectStackable
    {
        public bool DoStack(EffectInstance effectInstance);
    }
}