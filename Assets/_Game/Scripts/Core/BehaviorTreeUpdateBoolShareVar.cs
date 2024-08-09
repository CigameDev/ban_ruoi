using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using UnityEngine;

namespace SpaceShip.Core
{
    public class BehaviorTreeUpdateBoolShareVar : MonoBehaviour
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

        public SharedBool boolVariable;

        void Start()
        {
            boolVariable = (SharedBool)Tree.GetVariable(varName);
        }


        public void SetValue(bool value)
        {
            if (boolVariable != null)
            {
                boolVariable.SetValue(value);
            }
        }
    }

    [System.Serializable]
    public class SetSharedBoolValue : Action
    {
        public bool value;
        public SharedFloat sharedBool;

        public override void OnStart()
        {
            base.OnStart();
            sharedBool.SetValue(value);
        }
    }

}