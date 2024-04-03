using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ReceiveEffect : MonoBehaviour
    {
        public List<WeaponEffect> excludeEffects;
        public List<EffectInstance> effectInstances = new();
        public CharacterStatComponent target;

        public void ApplyEffect(EffectItem effect, CharacterStatComponent source)
        {
            if (source == null)
            {
                source = GetComponent<CharacterStatComponent>();
            }

            LoadTargetComp();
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

                if (isStack)
                {
                    effExists.effectController.ApplyEffectBehaviour(source, target);
                    return;
                }
            }

            effectInstances.Add(new EffectInstance()
            {
                effectController = effect.effectController.Clone(),
                effectItem = effect
            });
            effectInstances[^1].effectController.InitEffect(this, effect);
            effectInstances[^1].effectController.ApplyEffectBehaviour(source, target);
        }

        public void LoadTargetComp()
        {
            if (target != null) return;
            target = GetComponent<CharacterStatComponent>();
        }

        private void OnDisable()
        {
            for (int i = effectInstances.Count - 1; i >= 0; i--)
            {
                effectInstances[i].effectController.OnDisabled();
            }
        }
    }

    [System.Serializable]
    public class EffectInstance
    {
        [SerializeReference] public IEffectController effectController;
        public EffectItem effectItem;
    }
}