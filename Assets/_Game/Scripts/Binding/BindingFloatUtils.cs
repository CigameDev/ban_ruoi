using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Postica.BindingSystem;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Binding
{
    public class BindingFloatUtils : MonoBehaviour
    {
        public Bind<float> source;
        public Bind<float> target;
        [Tooltip("One Time When Awake")] public bool oneTime;

        private void Awake()
        {
            UpdateValue();
        }


        private void Start()
        {
            if (!oneTime)
            {
                source.ValueChanged -= OnChangeValue;
                source.ValueChanged += OnChangeValue;
            }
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
            // source.ValueChanged -= OnChangeValue;
        }

        private void UpdateValue()
        {
            target.Value = source.Value;
        }
    
        public int value;

        [Button]
        private void TestDoSth()
        {
            value++;
        }
    }

    [System.Serializable]
    public class StringFormatTemplate : IConverter<float, string>
    {
        public string template;

        public string Convert(float value)
        {
            if (!string.IsNullOrWhiteSpace(template)) return string.Format(template, value);
            return value.ToString();
        }

        public object Convert([CanBeNull] object value)
        {
            if (value == null) return string.Empty;
            if (float.TryParse(value.ToString(), out var val))
            {
                return Convert(System.Convert.ToSingle(value));
            }

            return string.Empty;
        }

        public string Id => "ConvertStringTemplate";
        public string Description => "ConvertStringTemplate";
        public bool IsSafe => true;
    }
}