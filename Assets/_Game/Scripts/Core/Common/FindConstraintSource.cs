using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Animations;

namespace SpaceShip.Core
{
    public class FindConstraintSource : MonoBehaviour
    {
        public List<ConstraintFindConfig> constraintFindConfigs;

        private void OnEnable()
        {
            UpdateConfig();
        }

        [Button]
        private void UpdateConfig()
        {
            foreach (var c in constraintFindConfigs)
            {
                c.DoConfig();
            }
        }
    }

    [System.Serializable]
    public class ConstraintFindConfig
    {
        public string gameObjectName;
        public Transform lookupHolder;
        public Behaviour constraintTarget;

        public virtual void DoConfig()
        {
            if (constraintTarget is IConstraint constraint)
            {
                var source = constraint.sourceCount;
                if (source == 0)
                {
                    var constraintSource = new ConstraintSource();
                    constraintSource.sourceTransform = LogicUtils
                        .FindChildObjectsByNameStartsWith(lookupHolder, gameObjectName).FirstOrDefault()?.transform;
                    constraint.AddSource(constraintSource);
                    constraint.constraintActive = true;
                }
            }
        }
        
        #if UNITY_EDITOR
        [Button]
        private void FocusSource()
        {
            var source = LogicUtils
                .FindChildObjectsByNameStartsWith(lookupHolder, gameObjectName).FirstOrDefault()?.transform;
             Selection.activeObject = source;
        }
        #endif
    }
}