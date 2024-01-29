using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using UnityEngine;

namespace SpaceShip.Core
{
    public class BehaviorTreeUpdateFloatShareVar : MonoBehaviour
    {
        public BehaviorTree tree;

        public BehaviorTree Tree
        {
            get
            {
                if (tree == null)
                {
                    tree = GetComponentInParent<BehaviorTree>();
                }

                return tree;
            }
        }
        public string varName = "waitFloatValue";

        public SharedFloat floatVariable;

        void Start()
        {
            floatVariable = (SharedFloat)Tree.GetVariable(varName);
        }


        public void SetValue(float value)
        {
            if (floatVariable != null)
            {
                floatVariable.SetValue(value);
            }
        }
    }

    [System.Serializable]
    public class SetSharedFloatValue : Action
    {
        public float value;
        public SharedFloat sharedFloat;

        public override void OnStart()
        {
            base.OnStart();
            sharedFloat.SetValue(value);
        }
    }

}