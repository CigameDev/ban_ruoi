using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IRequirement
	{
		bool IsMeetRequirement(object targetCheck);
		bool FillRequirement(object targetCheck, Action<bool> onSuccess, Action onFailed);
		Sprite GetIcon();
		string GetTextCost();

		void Reset();

		public void RegisterSuccessFillAction(Action callback);
		public void UnRegisterSuccessFillAction(Action callback);
		public void RegisterMeetRequireChanged(Action callback);
		public void UnRegisterMeetRequireChanged(Action callback);

		public string GetStateKey();
		bool IsSame(IRequirement requirementCheck);
	}
        
    public interface IControlRequirementDisplay
    {
        Sprite GetIcon(BaseRequirement requirement);
        string GetTextCost(BaseRequirement requirement);
    }
	
	
    [System.Serializable]
    public abstract class BaseRequirement : IRequirement
    {
        // [HideInInspector] 
        public bool isNotify = false;

        public virtual bool IsNotify
        {
            get { return isNotify; }
            set
            {
                isNotify = value;
                OnChangedNotifyStatus?.Invoke();
            }
        }

        public Action OnChangedNotifyStatus;

        [SerializeReference] public IControlRequirementDisplay controlRequirementDisplay;
        public Action callbackSuccessRequirement;
        public Action callbackMeetRequireChanged;

        public virtual bool IsMeetRequirement(object target)
        {
            return true;
        }

        public abstract bool FillRequirement(object target, Action<bool> onSuccess, Action onFailed);

        public Sprite GetIcon()
        {
            if (controlRequirementDisplay != null)
            {
                return controlRequirementDisplay.GetIcon(this);
            }

            return GetIconRequirement();
        }

        public string GetTextCost()
        {
            if (controlRequirementDisplay != null)
            {
                return controlRequirementDisplay.GetTextCost(this);
            }

            return GetTextCostRequirement();
        }

        protected virtual void OnSuccessRequirement(object target)
        {
            callbackSuccessRequirement?.Invoke();
            callbackMeetRequireChanged?.Invoke();
        }

        public abstract Sprite GetIconRequirement();
        public abstract string GetTextCostRequirement();
        public abstract void Reset();


        public void RegisterSuccessFillAction(Action callback)
        {
            callbackSuccessRequirement += callback;
        }

        public void UnRegisterSuccessFillAction(Action callback)
        {
            callbackSuccessRequirement -= callback;
        }

        public virtual void RegisterMeetRequireChanged(Action callback)
        {
            callbackMeetRequireChanged += callback;
        }

        public virtual void UnRegisterMeetRequireChanged(Action callback)
        {
            callbackMeetRequireChanged -= callback;
        }

        public abstract string GetStateKey();
        public abstract bool IsSame(IRequirement requirementCheck);
    }
}