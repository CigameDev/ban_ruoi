using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu(menuName = "Game Item SO/Effect Item", fileName = "EffectItem.asset")]
    public class EffectItem : BaseAbstractItem
    {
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
    public class EffectDamageOverTime : EffectController<EffectModifyPlaneStats>
    {
        public int channel;
        public List<StatModifier> listStatModifiers;
    }

    [System.Serializable]
    public class EffectFireRocket : EffectController<EffectModifyPlaneStats>
    {
        public UbhShotCtrl rocketShotCtrl;
        public bool hasRocket;
    }
}