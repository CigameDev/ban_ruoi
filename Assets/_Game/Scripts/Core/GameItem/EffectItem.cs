using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.ootii.Messages;
using MEC;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu(menuName = "Game Item SO/Effect Item", fileName = "EffectItem.asset")]
    public class EffectItem : BaseAbstractItem
    {
        public bool singleton;
        public bool isStackable;
        public bool autoStop;
        [ShowIf("autoStop")] public float durationExists;
        public ItemDropType dropType;

        [BoxGroup("Effect Config")] [SerializeReference]
        public IEffectController effectController;
    }

    public interface IEffectController
    {
        public void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem);

        public bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target);

        public IEffectController Clone();

        public void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target);

        public void ApplyEffectData(CharacterStatComponent target);
        void OnDisabled();
        void StopBehavior();
    }

    public abstract class EffectController<T> : IEffectController where T : EffectController<T>, new()
    {
        protected EffectItem _effectItem;
        protected ReceiveEffect _receiveEffect;

        [FoldoutGroup("Feedback", false)] [SerializeReference]
        public MMF_Feedback feedback;

        protected GameObject effectFeedback;

        protected MMF_Player _fbEffect;

        public virtual void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            _effectItem = effectItem;
            _receiveEffect = receiveEffect;

            if (feedback != null)
            {
                GameObject newGO = new GameObject(GetType().Name);
                newGO.transform.parent = receiveEffect.transform;
                newGO.transform.localPosition = Vector3.zero;
                newGO.transform.localRotation = Quaternion.identity;
                _fbEffect = newGO.AddComponent<MMF_Player>();
                feedback.Owner = _fbEffect;
                _fbEffect.FeedbacksList.Add(feedback);
            }
            // if(effectItem.)
        }

        public abstract bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target);

        public virtual IEffectController Clone()
        {
            var clone = new T();
            clone.feedback = (MMF_Feedback)Sirenix.Serialization.SerializationUtility.CreateCopy(feedback);
            return clone;
        }

        public virtual void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            PlayFeedback();
        }

        protected void PlayFeedback()
        {
            if (_fbEffect != null)
            {
                _fbEffect.PlayFeedbacks();
            }
        }

        public virtual void ApplyEffectData(CharacterStatComponent target)
        {
        }

        public virtual void OnDisabled()
        {
            StopBehavior();
        }

        public virtual void StopBehavior()
        {
        }
    }

    [System.Serializable]
    public class EffectModifyPlaneStats : EffectController<EffectModifyPlaneStats>
    {
        public StatType targetStats;

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }

        public List<StatModifier> listStatModifiers;
    }

    [System.Serializable]
    public class EffectDamageOverTime : EffectController<EffectDamageOverTime>
    {
        public WeaponEffect effect;
        public int channel;
        public float damageTime = 0f;
        public float duration;
        public List<StatModifier> statModifiers;
        public GameObject damageOverTimePrefab;
        public IDamageEffectBehaviour damageEffectBehaviour;

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            var eff = (EffectDamageOverTime)effectInstance.effectController;
            if (eff.channel == channel)
            {
                if (damageEffectBehaviour != null)
                {
                    damageEffectBehaviour.ResetCD(this, source, target);
                    return true;
                }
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
            clone.effect = effect;
            return clone;
        }

        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            if (_receiveEffect.excludeEffects.Contains(effect))
            {
                // Debug.Log($"excluded {_receiveEffect.excludeEffects.Contains(effect)} {effect}");
                return;
            }

            if (damageEffectBehaviour != null)
            {
                damageEffectBehaviour.ResetCD(this, source, target);
            }
            else
            {
                var obj = damageOverTimePrefab.Spawn(target.transform, target.transform.position);
                damageEffectBehaviour = obj.GetComponent<IDamageEffectBehaviour>();
                damageEffectBehaviour.ResetCD(this, source, target);
            }
        }

        public override void StopBehavior()
        {
            damageEffectBehaviour?.StopBehavior();
            base.StopBehavior();
        }
    }

    [System.Serializable]
    public class EffectFireRocket : EffectController<EffectFireRocket>
    {
        public UbhShotCtrl rocketShotCtrl;
        public bool hasRocket;

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }
    }

    [System.Serializable]
    public class EffectDropItem : EffectController<EffectDropItem>
    {
        public WeaponEffect effect;
        public int channel;
        public float duration;
        public List<StatModifier> statModifiers;
        public GameObject dropItemPrefab;
        public IDropItemBehaviour dropItemBehaviour;
        public DropItemConfig dropItemConfig;
        public DropItemEquipmentData equipmentItemData;
        public bool doNotStack;
        [ValueDropdown("GetAllAbilities")] public int abilityId;

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            if (doNotStack) return false;
            var eff = (EffectDropItem)effectInstance.effectController;
            if (eff.channel == channel)
            {
                return true;
            }

            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectDropItem)base.Clone();
            clone.channel = channel;
            clone.duration = duration;
            clone.statModifiers = statModifiers;
            clone.dropItemPrefab = dropItemPrefab;
            clone.effect = effect;
            clone.abilityId = abilityId;
            clone.equipmentItemData = equipmentItemData;
            clone.doNotStack = doNotStack;
            return clone;
        }

        public override void ApplyEffectData(CharacterStatComponent target)
        {
            if (_receiveEffect.excludeEffects.Contains(effect))
            {
                Debug.Log($"excluded {_receiveEffect.excludeEffects.Contains(effect)} {effect}");
                return;
            }

            if (dropItemBehaviour != null)
            {
                dropItemBehaviour.ApplyItem(this, target);
            }
            else
            {
                var obj = dropItemPrefab.Spawn(target.transform, target.transform.position);
                dropItemBehaviour = obj.GetComponent<IDropItemBehaviour>();
                dropItemBehaviour.ApplyItem(this, target);
            }
        }

#if UNITY_EDITOR
        private static IEnumerable GetAllAbilities()
        {
            var lstAbilityies =
                UnityEditor.AssetDatabase.LoadAssetAtPath<ListAbilities>("Assets/Resources/ListAbilities.asset");
            return lstAbilityies.listAbilities.Where(x => x.id >= 0).Select(x => new ValueDropdownItem(
                $"{x.id} - {x.name}"
                , x.id
            ));
            return UnityEditor.AssetDatabase.FindAssets("t:ScriptableObject")
                .Select(x => UnityEditor.AssetDatabase.GUIDToAssetPath(x))
                .Select(x => new ValueDropdownItem(x, UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>(x)));
        }
#endif
    }

    public enum ItemDropType
    {
        None = 0,
        Gold,
        MiniHP,
        MinorHP,
        Missile,
        PowerUp,
        Equipment
    }

    [System.Serializable]
    public class EffectHpRecover : EffectController<EffectHpRecover>,IConfigValueIncrease
    {
        public float startAmount = 5f;
        public float increaseAmount = 0.5f;
        private int level;
        private CharacterStatComponent _statsHolder;

        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            base.InitEffect(receiveEffect, effectItem);
            _statsHolder = receiveEffect.GetComponent<CharacterStatComponent>();

            GameDatabase.Instance.gameStateVariable.AddListener(OnGameStateChanged);
        }

        public override void OnDisabled()
        {
            GameDatabase.Instance.gameStateVariable.RemoveListener(OnGameStateChanged);
            base.OnDisabled();
        }

        private void OnGameStateChanged()
        {
            if (GameDatabase.Instance.gameStateVariable.GetCurrentState() == GameState.WaveEnd)
            {
                var hpManager = PlaneController.Instance.GetComponent<HealthManager>();
                hpManager.ChangeHp(hpManager.MaxHp * (startAmount + level * increaseAmount) / 100f);
                if (_fbEffect != null)
                    _fbEffect.PlayFeedbacks();
            }
        }

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            level++;
            return true;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectHpRecover)base.Clone();
            clone.startAmount = startAmount;
            clone.increaseAmount = increaseAmount;
            return clone;
        }

        public float StartValue
        {
            get => startAmount;
            set => startAmount = value;
        }
        public float IncreaseValue
        {
            get => increaseAmount;
            set => increaseAmount = value;
        }
        public bool IsCanConfig()
        {
            return true;
        }

        public void MarkSave()
        {
            
        }
    }

    [System.Serializable]
    public class EffectHeal : EffectController<EffectHeal>
    {
        public float percentMaxHp = 5f;

        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            base.InitEffect(receiveEffect, effectItem);
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
        }


        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            var hpManager = target.gameObject.GetComponent<HealthManager>();
            if (hpManager != null)
            {
                hpManager.ChangeHp(hpManager.MaxHp * (percentMaxHp) / 100f);
            }

            base.ApplyEffectBehaviour(source, target);
        }

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectHeal)base.Clone();
            clone.percentMaxHp = percentMaxHp;
            return clone;
        }
    }

    [System.Serializable]
    public class EffectAddStats : EffectController<EffectAddStats>
    {
        public List<StatModifier> statModifier;
        public float duration;

        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            base.InitEffect(receiveEffect, effectItem);
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
        }


        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            List<StatModifier> statsApply = statModifier.Select(x => x.Clone()).ToList();
            target.AddBuff(statsApply);
            if (duration > 0)
            {
                target.StartCoroutine(CorouRemoveBuff(duration, target, statsApply));
            }

            base.ApplyEffectBehaviour(source, target);
        }

        private IEnumerator CorouRemoveBuff(float f, CharacterStatComponent target, List<StatModifier> statsApply)
        {
            yield return new WaitForSeconds(f);
            target.RemoveBuff(statsApply);
        }


        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectAddStats)base.Clone();
            clone.statModifier = statModifier.Select(x => x.Clone()).ToList();
            clone.duration = duration;
            return clone;
        }
    }

    [System.Serializable]
    public class EffectAddStatNumberStack : EffectController<EffectAddStatNumberStack>, IConfigValueIncrease
    {
        public StatModifier modTemplate;
        public float startValue;
        public float increaseValue;

        private List<StatModifier> _runtimeModifieds;
        private int level;
        private CharacterStatComponent _target;

        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            _runtimeModifieds = new List<StatModifier>();
            base.InitEffect(receiveEffect, effectItem);
        }

        public override void OnDisabled()
        {
            for (int i = _runtimeModifieds.Count - 1; i >= 0; i--)
            {
                _target.RemoveStatModified(_runtimeModifieds[i]);
            }
            _runtimeModifieds.Clear();
            base.OnDisabled();
        }

        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            _target = target;
            AddNewMod(startValue,target);
            base.ApplyEffectBehaviour(source, target);
        }

        private void AddNewMod(float value,CharacterStatComponent target)
        {
            var newMod = modTemplate.Clone();
            newMod.Value = value;
            _runtimeModifieds.Add(newMod);
            target.AddStatModified(newMod);
        }

        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            level++;
            AddNewMod(increaseValue,target);
            return true;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectAddStatNumberStack)base.Clone();
            clone.modTemplate = modTemplate.Clone();
            clone.startValue = startValue;
            clone.increaseValue = increaseValue;
            return clone;
        }

        public float StartValue
        {
            get => startValue;
            set => startValue = value;
        }

        public float IncreaseValue 
        {
            get => increaseValue;
            set => increaseValue = value;
        }

        public bool IsCanConfig()
        {
            return true;
        }

        public void MarkSave()
        {
            
        }
    }

    [System.Serializable]
    public class EffectUpgradeBasicBullet : EffectController<EffectUpgradeBasicBullet>
    {
        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            base.InitEffect(receiveEffect, effectItem);
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
        }


        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            Manager.Instance.PowerUpAtkPartern(11);
            base.ApplyEffectBehaviour(source, target);
            Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
        }


        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectUpgradeBasicBullet)base.Clone();
            return clone;
        }
    }

    [System.Serializable]
    public class EffectAddExp : EffectController<EffectAddExp>
    {
        public float amountExp;

        public override void InitEffect(ReceiveEffect receiveEffect, EffectItem effectItem)
        {
            base.InitEffect(receiveEffect, effectItem);
        }

        public override void OnDisabled()
        {
            base.OnDisabled();
        }


        public override void ApplyEffectBehaviour(CharacterStatComponent source, CharacterStatComponent target)
        {
            MessageDispatcher.SendMessage(this, EventsMessages.SHOW_EXP_SLIDER, true, 0f);

            MMEventManager.TriggerEvent(new AddExpEvent()
            {
                amount = amountExp
            });
            base.ApplyEffectBehaviour(source, target);
            Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
        }


        public override bool DoStack(EffectInstance effectInstance, CharacterStatComponent source,
            CharacterStatComponent target)
        {
            return false;
        }

        public override IEffectController Clone()
        {
            var clone = (EffectAddExp)base.Clone();
            clone.amountExp = amountExp;
            return clone;
        }
    }


    #region interface

    public interface IConfigValueIncrease
    {
        public float StartValue { get; set; }
        public float IncreaseValue { get; set; }

        public bool IsCanConfig();
        public void MarkSave();
    }

    #endregion
}