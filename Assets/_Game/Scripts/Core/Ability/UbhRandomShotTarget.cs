using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    [AddComponentMenu("UniBulletHell/Shot Pattern/Random Shot Target")]
    public class UbhRandomShotTarget : UbhLinearLockOnShotRadius, ICustomFindTarget
    {
        [SerializeReference] public ISelectPosition selectPosition;

        public ISelectPosition SelectPosition
        {
            get
            {
                if (selectPosition == null)
                {
                    selectPosition = new SimpleSelectTarget();
                }

                return selectPosition;
            }
        }

        protected override Vector3 GetTarget()
        {
            var target = Vector3.zero;
            SelectPosition.GetTarget(out target);
            return target;
        }

        protected override void AimTarget()
        {
            //just to ignore check 
            _TargetTransform = this.transform;
        }

        public void UpdateSelectTargetPattern(ISelectPosition _selectPosition)
        {
            this.selectPosition = _selectPosition;
        }

        public ISelectPosition GetCurrentSelectTargetPattern()
        {
            return selectPosition;
        }
    }
    public interface ISupplyPosition
    {
        Vector3 GetPosition();

        public void RegisterOnStopSupply(UnityAction onStopSupply);
        public void UnRegisterOnStopSupply(UnityAction onStopSupply);
    }
    public interface ISelectPosition
    {
        bool GetTarget(out Vector3 target);
        bool GetTargetTransform(out Transform targetTransform,List<Transform> excludeList = null);
    }
    
    public interface ISelectPositionSelfActive : ISelectPosition
    {
        public void Active(MonoBehaviour owner);
        public void DeActive();
        public void RegisterOnTargetDetect(UnityAction callback);
        public void UnRegisterOnTargetDetect(UnityAction callback);
    }

    [System.Serializable]
    public class SimpleSelectTarget : ISelectPosition
    {
        public Vector3 GetTarget()
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            return new Vector3(
                Random.Range(-dimWidthHalf, dimWidthHalf),
                Random.Range(0f, dimHeightHalf),
                0f
            );
        }

        public bool GetTarget(out Vector3 target)
        {
            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            target = new Vector3(
                Random.Range(-dimWidthHalf, dimWidthHalf),
                Random.Range(0f, dimHeightHalf),
                0f
            );
            return true;
        }


        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            Debug.LogWarning("SimpleSelectTarget not support Get Target Transform");
            targetTransform = null;
            return false;
        }
    }

    [System.Serializable]
    public class FindEnemyTarget : ISelectPosition
    {
        public int channel;
        public Vector3 GetTarget()
        {
            Vector3 target = new Vector3(0, 100f, 0);
            GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
            if (genObj == null) return target;
            var genEnemy = genObj.GetComponent<GenEnemy>();
            if (genEnemy != null)
            {
                var listEnemies = genEnemy.GetListEnemies();

                var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
                if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;
            }

            return target;
        }

        public bool GetTarget(out Vector3 target)
        {
            target = new Vector3(0, 100f, 0);
            GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
            if (genObj == null) return false;
            var genEnemy = genObj.GetComponent<GenEnemy>();
            if (genEnemy != null)
            {
                var listEnemies = genEnemy.GetListEnemies().Where(x=> !x.isDying).ToList();

                var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
                if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;
            }

            return true;
        }

        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            targetTransform = null;
            GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
            if (genObj == null) return false;
            var genEnemy = genObj.GetComponent<GenEnemy>();
            if (genEnemy != null)
            {
                var listEnemies = genEnemy.GetListEnemies().Where(x=> !x.isDying && x is IMarkTarget markTarget && !markTarget.IsMarkByChannel(channel)).ToList();
                
                // Debug.Log($"Find Target {listEnemies.Count}");
                // listEnemies = listEnemies.Where(x=>  x is IMarkTarget markTarget && !markTarget.IsMarkByChannel(channel)).ToList();
                // Debug.Log($"Find Target Reduce Mark Target{listEnemies.Count}");

                if (excludeList != null)
                {
                    listEnemies = listEnemies.Where(x => !excludeList.Contains(x.transform)).ToList();
                    // Debug.Log($"Find Target Reduce {listEnemies.Count}");
                }
                if (listEnemies.Count == 0) return false;
                
                targetTransform = listEnemies[Random.Range(0, listEnemies.Count)].transform;
                // Debug.Log($"Find Target Select Target {targetTransform.GetInstanceID()}");
                return true;
            }

            return false;
        }
    }

    [System.Serializable]
    public class FindEnemyMainBossTarget : ISelectPosition
    {
        private FindEnemyTarget _findEnemyTarget;

        private FindEnemyTarget FindEnemyTarget
        {
            get
            {
                if (_findEnemyTarget == null)
                {
                    _findEnemyTarget = new FindEnemyTarget();
                }

                return _findEnemyTarget;
            }
        }

        public Vector3 GetTarget()
        {
            Vector3 target = new Vector3(0, 100f, 0);
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                return GenEnemy.Instance.ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform.position;
            }

            return FindEnemyTarget.GetTarget();
        }

        public bool GetTarget(out Vector3 target)
        {
            target = new Vector3(0, 100f, 0);
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                target = GenEnemy.Instance.ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform.position;
                return true;
            }

            return FindEnemyTarget.GetTarget(out target);
        }

        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            targetTransform = null;
            if (GenEnemy.Instance.ListBossActive.Count > 0)
            {
                targetTransform = GenEnemy.Instance.ListBossActive[Random.Range(0, GenEnemy.Instance.ListBossActive.Count)]
                    .transform;
                return true;
            }

            return FindEnemyTarget.GetTargetTransform(out targetTransform);
        }
    }

    [System.Serializable]
    public class FindEnemyDeath : ISelectPositionSelfActive,MMEventListener<EnemyDieEvent>
    {
        private bool _isFound = false;
        private Vector3 _foundTargetPos;
        private Transform _foundTarget;
        private MonoBehaviour _owner;
        private UnityAction OnTargetDetect;
        public void Active(MonoBehaviour owner)
        {
            _owner = owner;
            MMEventManager.AddListener(this);
        }

        public void DeActive()
        {
            OnTargetDetect = null;
            MMEventManager.RemoveListener(this);
        }
        public bool GetTarget(out Vector3 target)
        {
            target  = Vector3.zero;;
            if (_isFound)
            {
                target = _foundTargetPos;
                return true;
            }

            return false;
        }

        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            targetTransform  =null;
            if (_isFound)
            {
                targetTransform = _foundTarget;
                return true;
            }

            return false;
        }


        public void RegisterOnTargetDetect(UnityAction callback)
        {
            OnTargetDetect += callback;
        }

        public void UnRegisterOnTargetDetect(UnityAction callback)
        {
            OnTargetDetect -= callback;
        }

        public void OnMMEvent(EnemyDieEvent eventType)
        {
            _isFound = true;
            _foundTarget = eventType.enemy.transform;
            _foundTargetPos =_foundTarget.position;
            OnTargetDetect?.Invoke();
        }
    }
}