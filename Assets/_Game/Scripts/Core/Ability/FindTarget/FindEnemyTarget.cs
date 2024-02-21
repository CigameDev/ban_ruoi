using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class FindEnemyTarget : IFindTarget
    {
        public int channel;
        public ChannelHandleTarget channelHandle = ChannelHandleTarget.AvoidSame;
        private Vector3 _memoryTarget;
        private Transform _memoryTargetTransform;
        private GenEnemy _genEnemy;

        public GenEnemy GenEnemy
        {
            get
            {
                if (_genEnemy == null)
                {
                    GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
                    if (genObj == null) return null;
                    _genEnemy = genObj.GetComponent<GenEnemy>();
                }

                return _genEnemy;
            }
        }

        public Vector3 GetTarget()
        {
            Vector3 target = new Vector3(0, 100f, 0);
            if (GenEnemy == null) return target;
            var listEnemies = GetPoolTarget();

            var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
            if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;

            return target;
        }

        public bool GetTarget(out Vector3 target)
        {
            target = new Vector3(0, 100f, 0);
            if (GenEnemy == null) return false;
            var listEnemies = GetPoolTarget();

            var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
            if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;

            return true;
        }

        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            targetTransform = null;
            _memoryTargetTransform = targetTransform;
            if (GenEnemy == null) return false;
            var listEnemies = GetPoolTarget();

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
            _memoryTargetTransform = targetTransform;
            // Debug.Log($"Find Target Select Target {targetTransform.GetInstanceID()}");
            return true;
        }

        private List<EnemyController> GetPoolTarget()
        {
            var lst1 = GenEnemy.GetListEnemies().Where(x =>
                !x.isDying 
            );
            var lst2 = lst1.Where(IsCanTargetByChannel);
            var enemyControllers = lst2.ToList();
            if (channelHandle == ChannelHandleTarget.NoSame || enemyControllers.Any()) return enemyControllers.ToList();
            return lst1.ToList();
        }

        private bool IsCanTargetByChannel(object targetCheck)
        {
            var markTarget = targetCheck as IMarkTarget;
            if (markTarget == null || channelHandle == ChannelHandleTarget.Ignore) return true;
            return !markTarget.IsMarkByChannel(channel);
        }

        public ISupplyPosition GetLockOn(bool reValidTarget = false)
        {
            if (reValidTarget)
            {
                GetTargetTransform(out _);
            }

            return new SupplyPositionTransform() { target = _memoryTargetTransform };
        }

        public IFindTarget Clone()
        {
            return new FindEnemyTarget()
            {
                channel = channel
            };
        }
    }

    public enum ChannelHandleTarget
    {
        Ignore,
        NoSame,
        AvoidSame
    }
}