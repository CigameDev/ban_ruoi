using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using UnityEngine;

namespace SpaceShip.UI
{
    [System.Serializable]
    public class SimpleLockFeature : BaseLockFeature, MMEventListener<DoUnlockFeature>
    {
        public string idFeature;
        public PlayerData PlayerData => GameDatabase.Instance.playerDataVariable.Value;

        public override bool IsAvailable()
        {
            base.IsAvailable();
            return PlayerData.UnlockedFeatures.IndexOf(idFeature) >= 0 ||
                   PlayerData.UnlockedFeatures.IndexOf("all") >= 0;
        }

        public void OnMMEvent(DoUnlockFeature eventType)
        {
            Debug.Log($"Listen unlock {idFeature} {eventType.idFeature}");
            if (eventType.idFeature == idFeature)
            {
                ProcessUnlock();
            }
        }

        public void ProcessUnlock()
        {
            if (!IsAvailable())
            {
                PlayerData.UnlockedFeatures.Add(idFeature);
            }

            callback?.Invoke();
        }

        private int _countListen = 0;

        public override void RegisterOnLockStateChanged(Action onChangeLockState)
        {
            base.RegisterOnLockStateChanged(onChangeLockState);
            // Debug.Log($"Listen unlock {idFeature} Register");
            _countListen++;
            if (_countListen > 0)
            {
                // Debug.Log($"Listen unlock {idFeature} Register 2");
                MMEventManager.AddListener(this);
            }
        }

        public override void UnRegisterOnLockStateChanged(Action onChangeLockState)
        {
            base.UnRegisterOnLockStateChanged(onChangeLockState);
            // Debug.Log($"Listen unlock {idFeature} UnRegister");
            _countListen--;
            if (_countListen <= 0)
            {
                // Debug.Log($"Listen unlock {idFeature} UnRegister 2");
                MMEventManager.RemoveListener(this);
            }
        }

        public override string GetId()
        {
            return idFeature;
        }
    }

    public interface ILockFeature
    {
        bool IsAvailable();
        void RegisterOnLockStateChanged(Action onChangeLockState);
        void UnRegisterOnLockStateChanged(Action onChangeLockState);

        string GetId();
    }

    [System.Serializable]
    public abstract class BaseLockFeature : ILockFeature
    {
        protected Action callback;

        public virtual bool IsAvailable()
        {
            return true;
        }

        public virtual void RegisterOnLockStateChanged(Action onChangeLockState)
        {
            callback += onChangeLockState;
        }

        public virtual void UnRegisterOnLockStateChanged(Action onChangeLockState)
        {
            callback -= onChangeLockState;
        }

        public abstract string GetId();
    }


    [System.Serializable]
    public class DoUnlockFeature
    {
        public string idFeature;
        public bool usePanelUnlock;
        public Sprite featureIcon;
        public string featureName;
        public Transform targetFly;
    }

    [System.Serializable]
    public class FeatureUnLock
    {
        public string idFeature;
    }


    [System.Serializable]
    public class SOLockFeature : BaseLockFeature, MMEventListener<DoUnlockFeature>
    {
        public StringVariable idFeature;
        public PlayerData PlayerData => GameDatabase.Instance.playerDataVariable.Value;

        public string FeatureID => idFeature == null ? string.Empty : idFeature;
        public override bool IsAvailable()
        {
            base.IsAvailable();
            return idFeature != null && (PlayerData.UnlockedFeatures.IndexOf(idFeature) >= 0 ||
                                         PlayerData.UnlockedFeatures.IndexOf("all") >= 0);
        }

        public void OnMMEvent(DoUnlockFeature eventType)
        {
            // Debug.Log($"Listen unlock {idFeature}");
            if (eventType.idFeature == FeatureID)
            {
                ProcessUnlock();
            }
        }

        public void ProcessUnlock()
        {
            if(string.IsNullOrWhiteSpace(FeatureID)) return;
            if (!IsAvailable())
            {
                PlayerData.UnlockedFeatures.Add(FeatureID);
            }

            callback?.Invoke();
        }

        private int _countListen = 0;

        public override void RegisterOnLockStateChanged(Action onChangeLockState)
        {
            base.RegisterOnLockStateChanged(onChangeLockState);
            // Debug.Log($"Listen unlock {idFeature} Register");
            _countListen++;
            if (_countListen > 0)
            {
                // Debug.Log($"Listen unlock {idFeature} Register 2");
                MMEventManager.AddListener(this);
            }
        }

        public override void UnRegisterOnLockStateChanged(Action onChangeLockState)
        {
            base.UnRegisterOnLockStateChanged(onChangeLockState);
            // Debug.Log($"Listen unlock {idFeature} UnRegister");
            _countListen--;
            if (_countListen <= 0)
            {
                // Debug.Log($"Listen unlock {idFeature} UnRegister 2");
                MMEventManager.RemoveListener(this);
            }
        }

        public override string GetId()
        {
            return FeatureID;
        }
    }
}