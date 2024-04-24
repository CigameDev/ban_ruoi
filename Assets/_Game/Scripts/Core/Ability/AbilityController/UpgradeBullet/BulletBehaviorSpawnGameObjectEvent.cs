using System.Collections;
using System.Collections.Generic;
using MEC;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletBehaviorSpawnGameObjectEvent : BaseBulletBehavior<BulletBehaviorSpawnGameObjectEvent>
    {
        public GameObject prefabSpawn;
        public SpawnMode spawnMode = SpawnMode.World;

        [ValueDropdown("EventOption")] public string eventSubscribeName;

        private static IEnumerable EventOption = new ValueDropdownList<string>()
        {
            { "startMove", "startMove" },
            { "attack", "attack" },
            { "arrived", "arrived" },
            { "hit", "hit" },
            { "endLife", "endLife" },
        };

        public int timeLimit = -1;
        private int _countTime;
        public Vector3 offset;
        public float delay;
        public bool useBulletRotation;
        [SerializeReference] public IBulletBehavior bulletBehaviorApply;

        public bool autoPool = false;
        public int poolSize = 5;
        public bool autoDestroyAfterSpawn;

        [ShowIf("@autoDestroy")] [MinValue(0f)]
        public float destroyDelay = 0.5f;

        public override void Init(UbhBullet bullet)
        {
            base.Init(bullet);
            _countTime = 0;
            bullet.bulletCustomEvent += OnEventRaise;
        }

        private void OnEventRaise(string eventName)
        {
            if (eventName.Equals(eventSubscribeName))
            {
                _countTime++;
                if (timeLimit >= 0 && _countTime >= timeLimit)
                {
                    _bullet.bulletCustomEvent -= OnEventRaise;
                }

                if (autoPool)
                {
                    ObjectPool.PoolObjectIfNotInPool(prefabSpawn, poolSize);
                }

                var prefabState = prefabSpawn.gameObject.activeSelf;
                prefabSpawn.gameObject.SetActive(false);
                var newInstance = prefabSpawn.Spawn();
                prefabSpawn.gameObject.SetActive(prefabState);
                if (spawnMode == SpawnMode.Local)
                {
                    newInstance.transform.SetParent(_bullet.transform);
                    newInstance.transform.localPosition = Vector3.zero + offset;
                    newInstance.transform.localRotation = Quaternion.identity;
                }
                else
                {
                    newInstance.transform.position = _bullet.transform.position + offset;
                    newInstance.transform.rotation =
                        useBulletRotation ? _bullet.transform.rotation : Quaternion.identity;
                    newInstance.transform.localScale = _bullet.transform.lossyScale;
                }

                // Debug.DrawLine(_bullet.transform.position,(Vector2)_bullet.transform.position + Vector2.up*10f,Color.green,1f);
                _bullet.OnSubBulletSpawn(newInstance);
                if (bulletBehaviorApply != null && newInstance.TryGetComponent<UbhBullet>(out var newBullet))
                {
                    newBullet.AddBulletBehavior(bulletBehaviorApply.Clone());
                }

                if (delay > 0)
                {
                    Timing.CallDelayed(delay, Segment.Update, () => { newInstance.gameObject.SetActive(true); });
                }
                else
                {
                    Timing.CallDelayed(0f, Segment.LateUpdate, () => { newInstance.gameObject.SetActive(true); });
                }

                if (autoDestroyAfterSpawn)
                {
                    Timing.CallDelayed((delay > 0 ? delay : 0) + destroyDelay, Segment.Update, () =>
                    {
                        if (newInstance.activeInHierarchy)
                        {
                            newInstance.Recycle();
                        }
                    });
                }
            }
        }

        private void IESpawnGameObject()
        {
        }

        protected override void OnActive()
        {
        }

        protected override void OnDeActive()
        {
        }

        public override void OnDestroy()
        {
            _bullet.bulletCustomEvent -= OnEventRaise;
            base.OnDestroy();
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletBehaviorSpawnGameObjectEvent)base.Clone();
            clone.prefabSpawn = prefabSpawn;
            clone.eventSubscribeName = eventSubscribeName;
            clone.spawnMode = spawnMode;
            clone.timeLimit = timeLimit;
            clone.offset = offset;
            clone.useBulletRotation = useBulletRotation;
            clone.bulletBehaviorApply = bulletBehaviorApply?.Clone();
            clone.autoPool = autoPool;
            clone.poolSize = poolSize;
            clone.autoDestroyAfterSpawn = autoDestroyAfterSpawn;
            clone.destroyDelay = destroyDelay;
            return clone;
        }
        public enum SpawnMode
        {
            Local,
            World
        }
    }
}