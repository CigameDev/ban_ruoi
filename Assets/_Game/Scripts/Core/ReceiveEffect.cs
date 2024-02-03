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

            bool isStack = false;
            foreach (var effExists in effectInstances)
            {
                if (effExists.effectItem == effect)
                {
                    isStack = effExists.effectController.DoStack(effExists);
                }

                if (isStack) return;
            }

            effectInstances.Add(new EffectInstance()
            {
                effectController = effect.effectController.Clone(),
                effectItem = effect
            });
            effectInstances[^1].effectController.InitEffect(this, effect);
        }
    }

    [System.Serializable]
    public class EffectInstance
    {
        [SerializeReference] public IEffectController effectController;
        public EffectItem effectItem;
    }
}