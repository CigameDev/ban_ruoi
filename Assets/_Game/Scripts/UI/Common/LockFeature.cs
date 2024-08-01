using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.UI
{
	public class LockFeature : MonoBehaviour
    {
        [SerializeReference] private ILockFeature lockFeature;
        public UnityEvent OnLock;
        public UnityEvent OnChangeUnLock;
        private bool isLock;
        private bool _isInit = false;

        public static Dictionary<string, List<LockFeature>> lockManager;

        public static Dictionary<string, List<LockFeature>> LockManager
        {
            get
            {
                if (lockManager == null)
                {
                    lockManager = new Dictionary<string, List<LockFeature>>();
                }

                return lockManager;
            }
        }

        public static void RegisterLockFeature(string idFeature, LockFeature lockItem)
        {
            LockManager.TryGetValue(idFeature, out var locks);
            if (locks == null)
            {
                locks = new List<LockFeature>();
                LockManager.Add(idFeature, locks);
            }

            locks.Add(lockItem);
        }

        public static void UnRegisterLockFeature(string idFeature, LockFeature lockItem)
        {
            LockManager.TryGetValue(idFeature, out var locks);

            locks?.Remove(lockItem);
        }

        public static void OnLockFeatureUnlockDone(string idFeature, LockFeature lockItem)
        {
            UnRegisterLockFeature(idFeature, lockItem);
            Debug.Log($"OnLockFeatureUnlockDone {LockManager[idFeature].Count}");
            if (!LockManager.ContainsKey(idFeature) || LockManager[idFeature].Count == 0)
            {
                MMEventManager.TriggerEvent(new FeatureUnLock
                {
                    idFeature = idFeature
                });
            }
        }

        private void Start()
        {
            _isInit = true;
            if (!lockFeature?.IsAvailable() ?? false)
            {
                isLock = true;
                OnLock?.Invoke();
                lockFeature.RegisterOnLockStateChanged(OnUnlock);
                RegisterLockFeature(lockFeature.GetId(), this);
            }
            else
            {
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_isInit && isLock)
            {
                lockFeature.RegisterOnLockStateChanged(OnUnlock);
                RegisterLockFeature(lockFeature.GetId(), this);
            }
        }

        private void OnDisable()
        {
            if (isLock)
            {
                lockFeature.UnRegisterOnLockStateChanged(OnUnlock);
                UnRegisterLockFeature(lockFeature.GetId(), this);
            }
        }

        private void OnUnlock()
        {
            if (!isLock) return;
            isLock = false;
            OnChangeUnLock?.Invoke();
            enabled = false;
            OnLockFeatureUnlockDone(lockFeature.GetId(), this);
        }
    }
}