using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class FindEnemyTarget : IFindTarget
    {
        public int channel;
        private Vector3 _memoryTarget;
        private Transform _memoryTargetTransform;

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
                var listEnemies = genEnemy.GetListEnemies().Where(x => !x.isDying).ToList();

                var rand = listEnemies.Count - 1 >= 0 ? Random.Range(0, listEnemies.Count) : -1;
                if (listEnemies.Count > 0 && rand > -1) target = listEnemies[rand].transform.position;
            }

            return true;
        }

        public bool GetTargetTransform(out Transform targetTransform, List<Transform> excludeList = null)
        {
            targetTransform = null;
            _memoryTargetTransform = targetTransform;
            GameObject genObj = GameObject.FindGameObjectWithTag("GenEnemy");
            if (genObj == null) return false;
            var genEnemy = genObj.GetComponent<GenEnemy>();
            if (genEnemy != null)
            {
                var listEnemies = genEnemy.GetListEnemies().Where(x =>
                    !x.isDying && x is IMarkTarget markTarget && !markTarget.IsMarkByChannel(channel)).ToList();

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

            return false;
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
}