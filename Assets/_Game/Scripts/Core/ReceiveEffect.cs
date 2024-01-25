using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ReceiveEffect : MonoBehaviour
    {
        public List<EffectInstance> effectInstances = new();

        public void ApplyEffect(EffectItem effect)
        {
            if (effect.singleton)
            {
                if (effectInstances.FirstOrDefault(x => x.effectItem == effect) != null)
                {
                    return;
                }
            }
            
        }
    }

    [System.Serializable]
    public class EffectInstance
    {
        public IEffectController effectController;
        public EffectItem effectItem;
    }
}