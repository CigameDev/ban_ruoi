using System;
using System.Collections;
using System.Collections.Generic;
using Postica.BindingSystem;
using UnityEngine;

namespace SpaceShip.Binding
{
    public class BindingFloatUtils : MonoBehaviour
    {
        public Bind<float> source;
        public Bind<float> target;
        [Tooltip("One Time When Awake")]
        public bool oneTime;

        private void Awake()
        {
            UpdateValue();
        }


        private void Start()
        {
            if (!oneTime)
                source.ValueChanged += OnChangeValue;
        }

        private void OnDisable()
        {
            if (!oneTime)
                source.ValueChanged -= OnChangeValue;
        }

        private void OnChangeValue(float oldvalue, float newvalue)
        {
            Debug.Log($"Value Binding Changed {oldvalue} => {newvalue}");
            target.Value = newvalue;
            source.ValueChanged -= OnChangeValue;
        }

        private void UpdateValue()
        {
            target.Value = source.Value;
        }
    }

}