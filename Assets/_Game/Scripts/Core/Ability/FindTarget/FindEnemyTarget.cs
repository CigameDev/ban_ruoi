using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class FindEnemyTarget : BaseFindTarget<FindEnemyTarget>, IDoMarkTarget
    {
        public int channel;
        [SerializeReference] public IPriorityTarget priorityTarget;
        public bool refreshTargetWhenLost = false;

        public IPriorityTarget PriorityTarget
        {
            get
            {
                if (priorityTarget == null)
                {
                    priorityTarget = new SelectRandomTarget();
                }

                return priorityTarget;
            }
        }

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


        private bool _isFound;

        public override bool GetCurrentTarget(out Vector3 target)
        {
            target = _memoryTarget;
            return _isFound;
        }

        public override bool GetTarget(out Vector3 target, Transform requestOwner)
        {
            _isFound = false;
            target = new Vector3(0, 100f, 0);
            if (GenEnemy == null) return false;
            var listEnemies = GetPoolTarget();

            var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
            if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;

            _isFound = true;
            return true;
        }

        public override bool GetTargetTransform(out Transform targetTransform, Transform requestOwner,
            List<Transform> excludeList = null)
        {
            _isFound = false;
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

            targetTransform = SelectTarget(listEnemies.Cast<MonoBehaviour>().ToList(), requestOwner);
            _memoryTargetTransform = targetTransform;
            if (_memoryTargetTransform != null)
            {
                _memoryTarget = _memoryTargetTransform.transform.position;
                _isFound = true;
                return true;
            }

            // Debug.Log($"Find Target Select Target {targetTransform.GetInstanceID()}");
            return false;
        }


        private List<EnemyController> GetPoolTarget()
        {
            var lst1 = GenEnemy.GetListEnemies().Where(x =>
                !x.isDying && x.IsCanTarget()
            );
            if (channelHandle is ChannelHandleTarget.MustSame or ChannelHandleTarget.PrioritySame)
            {
                var checkExists = lst1.FirstOrDefault(x => x is IMarkTarget mt && mt.IsMarkByChannel(channel));
                if (checkExists != null)
                {
                    return new List<EnemyController>() { checkExists };
                }

                if (channelHandle is ChannelHandleTarget.MustSame) //must same so return empty pool
                {
                    return new List<EnemyController>();
                }
            }

            var lst2 = lst1.Where(IsCanTargetByChannel);
            var enemyControllers = lst2.ToList();
            if (channelHandle == ChannelHandleTarget.NoSame || enemyControllers.Any()) return enemyControllers.ToList();
            return lst1.ToList();
        }

        private bool IsCanTargetByChannel(object targetCheck)
        {
            var markTarget = targetCheck as IMarkTarget;
            if (markTarget == null || channelHandle == ChannelHandleTarget.Ignore) return true;

            // Debug.Log($"Check Mark By Channel {markTarget.IsMarkByChannel(channel)}");
            return !markTarget.IsMarkByChannel(channel);
        }

        public override ISupplyPosition GetLockOn(Transform requestOwner, bool reValidTarget = false)
        {
            if (reValidTarget)
            {
                GetTargetTransform(out _, requestOwner);
            }

            return new SupplyPositionTransform()
            {
                target = _memoryTargetTransform, findTarget = this,
                refreshWhenLostTarget = refreshTargetWhenLost,
                originRequestOwner = requestOwner
            };
        }

        public override IFindTarget Clone()
        {
            var clone = (FindEnemyTarget)base.Clone();
            clone.channel = channel;
            clone.channelHandle = channelHandle;
            clone.priorityTarget = priorityTarget;
            clone.refreshTargetWhenLost = refreshTargetWhenLost;
            return clone;
        }

        protected Transform SelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            var target = PriorityTarget.SelectTarget(availableTargets, requestOwner);
            return target;
        }

        public void DoMarkTarget(object source, IMarkTarget target)
        {
            if (target != null)
            {
                target.MarkTarget(channel, source);
            }
        }

        public void DoUnMarkTarget(object source, IMarkTarget target)
        {
            if (target != null)
            {
                target.UnMarkTarget(source);
            }
        }
    }

    public enum ChannelHandleTarget
    {
        Ignore,
        NoSame,
        AvoidSame,
        MustSame,
        PrioritySame
    }

    public enum TargetPriority
    {
        Random,
        Nearest,
        Farthest
    }

    public interface IPriorityTarget
    {
        public Transform SelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner);
    }

    [System.Serializable]
    public abstract class BasePriorityTarget : IPriorityTarget
    {
        public virtual Transform SelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            if (availableTargets == null || availableTargets.Count == 0) return null;
            return DoSelectTarget(availableTargets, requestOwner);
        }

        protected abstract Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner);
    }

    [System.Serializable]
    public class SelectNearestTarget : BasePriorityTarget
    {
        protected override Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            return availableTargets
                .OrderBy(x => Vector3.SqrMagnitude(requestOwner.transform.position - x.transform.position))
                .FirstOrDefault()
                ?.transform;
        }
    }

    [System.Serializable]
    public class SelectFarthestTarget : BasePriorityTarget
    {
        protected override Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            return availableTargets
                .OrderByDescending(x => Vector3.SqrMagnitude(requestOwner.transform.position - x.transform.position))
                .FirstOrDefault()
                ?.transform;
        }
    }

    [System.Serializable]
    public class SelectRandomTarget : BasePriorityTarget
    {
        protected override Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            return availableTargets[Random.Range(0, availableTargets.Count)].transform;
        }
    }

    [System.Serializable]
    public class SelectForwardTarget : BasePriorityTarget
    {
        public float width;
        public float range;

        protected override Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            var rect = new Rect(requestOwner.transform.position.x - width / 2f, requestOwner.transform.position.y,
                width, range);
            return availableTargets
                .Where(x => rect.Contains(x.transform.position))
                .OrderBy(x => Vector3.SqrMagnitude(requestOwner.transform.position - x.transform.position))
                .FirstOrDefault()
                ?.transform;
        }
    }

    [System.Serializable]
    public class SelectInCircleRadius : BasePriorityTarget
    {
        public float radius;
        public bool radiusDependOwnerScale;

        protected override Transform DoSelectTarget(List<MonoBehaviour> availableTargets, Transform requestOwner)
        {
            return availableTargets.FirstOrDefault(x =>
                Vector2.Distance(requestOwner.transform.position, x.transform.position) <=
                (radius * (radiusDependOwnerScale ? requestOwner.lossyScale.x : 1f)))?.transform;
        }
    }
}