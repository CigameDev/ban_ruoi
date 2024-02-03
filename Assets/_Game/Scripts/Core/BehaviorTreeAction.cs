using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Action = BehaviorDesigner.Runtime.Tasks.Action;

namespace SpaceShip.Core
{
    public class BehaviorTreeAction : MonoBehaviour
    {
        [SerializeReference] public Action behaviorAction;
        private bool update;

        private void OnDisable()
        {
            EndAction();
        }

        private void Update()
        {
            if (!update) return;
            behaviorAction?.OnUpdate();
        }

        public void DoAction()
        {
            behaviorAction.OnStart();
            update = true;
        }

        public void EndAction()
        {
            update = false;
        }
    }
}