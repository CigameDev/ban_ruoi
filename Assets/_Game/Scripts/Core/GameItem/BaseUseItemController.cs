using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public abstract class BaseUseItemController<T> : IBaseUseItemController where T : BaseUseItemController<T>, new()
    {
        public enum DurationType
        {
            Custom,
            Time,
        }

        [Tooltip("Dung de filter doi tuong nao se dung  controller nay ,empty => use for all")]
        public string id;

        public bool oneShotItem;
        public bool _isSingleton;

        [Sirenix.OdinInspector.HideIf("oneShotItem")]
        public DurationType durationType;

        [Sirenix.OdinInspector.ShowIf("IsShowDuration")]
        public float duration = 1;

        [Sirenix.OdinInspector.ShowIf("IsShowDuration")] [SerializeReference]
        public IProgressLevel levelMathDuration;

#if UNITY_EDITOR
        private bool IsShowDuration => durationType == DurationType.Time && !oneShotItem;
#endif

        protected float CurrentTime { get; set; }

        [SerializeReference]
        public IFindEffectOwner findEffectOwner;
        public IFindEffectOwner GetFindOwner()
        {
            return findEffectOwner;
        }

        public bool IsActive { get; set; }
        public string ID => id;
        public GameObject InstanceObject { get; set; }
        public IOwnerEffect Owner { get; set; }
        public BaseItem MainItem { get; set; }

        public SlotInventory SlotInventory { get; set; }

        public int Level => SlotInventory != null && SlotInventory.dataExtend != null
            ? SlotInventory.dataExtend.Level
            : 1;

        public int Quantity { get; set; }

        public float Duration => levelMathDuration != null && SlotInventory != null && SlotInventory.dataExtend != null
            ? (float) levelMathDuration.GetValueAtLevel(duration, SlotInventory.dataExtend.Level)
            : duration;

        //return false if dont need to add inventory
        //run 1st
        public virtual bool RemoveAfterUse()
        {
            return true;
        }

        public virtual bool NeedUpdate()
        {
            return !oneShotItem;
        }

        //check controller complete
        public virtual bool isComplete()
        {
            return durationType == DurationType.Time && CurrentTime < 0;
        }

        public bool isSingleton()
        {
            return _isSingleton;
        }

        public virtual void OnStart()
        {
        }

        //call when controller complete or remove from inventory
        public virtual void OnDestroy()
        {
        }

        // if NeedUpdate() return true this function call every frame
        public virtual void UpdateController()
        {
            if (durationType == DurationType.Time && CurrentTime > 0)
            {
                CurrentTime -= Time.deltaTime;
            }
        }

        public virtual void RefreshData()
        {
        }

        public virtual IBaseUseItemController Clone()
        {
            var controller = new T();
            controller.id = id;
            controller.oneShotItem = oneShotItem;
            controller._isSingleton = _isSingleton;
            controller.duration = Duration;
            controller.durationType = durationType;
            controller.levelMathDuration = levelMathDuration;
            controller.findEffectOwner = findEffectOwner;
            return controller;
        }


        // init Controller run after RequestAddInventory()
        //run 2nd
        public virtual void Init(IOwnerEffect owner, BaseItem mainItem, SlotInventory slot)
        {
            SlotInventory = slot;
            MainItem = mainItem;
            Owner = owner;
            CurrentTime = Duration;
            IsActive = true;
        }

        public abstract bool IsSame(IBaseUseItemController controller);

    }
	
    public interface IOwnerEffect
    {
        void AddUseItemController(IBaseUseItemController controller);
    }
    
}