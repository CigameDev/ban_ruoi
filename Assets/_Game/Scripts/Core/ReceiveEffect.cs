using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [DisallowMultipleComponent]
    public class ReceiveEffect : MonoBehaviour
    {
        public List<WeaponEffect> excludeEffects;
        public List<EffectInstance> effectInstances = new();
        public CharacterStatComponent target;

        private HealthManager _healthManager;
        private void Awake()
        {
            _healthManager = GetComponent<HealthManager>();
            if (_healthManager != null)
            {
                _healthManager.died += OnOwnerDie;
            }
        }

        private void OnDestroy()
        {
            if (_healthManager != null)
            {
                _healthManager.died -= OnOwnerDie;
            }
        }

        private void OnOwnerDie(HealthManager obj)
        {
            StopAllEffect();
        }


        public void ApplyEffect(EffectItem effect, CharacterStatComponent source)
        {
            if(_healthManager == null || _healthManager.isDead) return;
            if (source == null)
            {
                source = GetComponent<CharacterStatComponent>();
            }

            LoadTargetComp();
            var findExists = effectInstances.FirstOrDefault(x => x.effectItem == effect);
            if (effect.singleton && findExists != null && findExists.active)
            {
                return;
            }


            if (findExists != null && !findExists.active)
            {
                findExists.effectController.ApplyEffectBehaviour(source, target);
                findExists.active = true;
                CheckForAutoStop(findExists);
                return;
            }

            bool isStack = false;
            foreach (var effExists in effectInstances)
            {
                if (effExists.effectItem == effect)
                {
                    isStack = effExists.effectController.DoStack(effExists,source, target);
                }

                if (isStack)
                {
                    return;
                }
            }

            effectInstances.Add(new EffectInstance()
            {
                effectController = effect.effectController.Clone(),
                effectItem = effect
            });
            var effIns = effectInstances[^1];
            effIns.effectController.InitEffect(this, effect);
            effIns.active = true;
            effIns.effectController.ApplyEffectBehaviour(source, target);
            CheckForAutoStop(effIns);
        }

        private void CheckForAutoStop(EffectInstance effIns)
        {
            if (effIns.effectItem.autoStop)
            {
                if (effIns.effectItem.durationExists <= 0)
                {
                    effIns.effectController.StopBehavior();
                    effIns.active = false;
                }
                else
                {
                    StartCoroutine(DoDelayAction(effIns.effectItem.durationExists, () =>
                    {
                        effIns.effectController.StopBehavior();
                        effIns.active = false;
                    }));
                }
            }
        }


        private IEnumerator DoDelayAction(float delay, UnityAction action)
        {
            yield return new WaitForSeconds(delay);
            action?.Invoke();
        }

        public void LoadTargetComp()
        {
            if (target != null) return;
            target = GetComponent<CharacterStatComponent>();
        }

        private void OnDisable()
        {
            StopAllEffect();
        }

        private void StopAllEffect()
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
        public bool active;
    }
}