using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BoolVariableMonitor : MonoBehaviour
    {
        public BoolVariable boolVariable;

        public UnityEvent onValueTrue;
        public UnityEvent onValueFalse;

        private void OnEnable()
        {
            boolVariable.AddListener(ValidStateVariable);
        }

        private void OnDisable()
        {
            boolVariable.RemoveListener(ValidStateVariable);
        }
        
        
        private void ValidStateVariable(bool newState)
        {
            if (newState)
            {
                onValueTrue?.Invoke();
            }
            else
            {
                onValueFalse?.Invoke();
            }
            
        }

    }
}