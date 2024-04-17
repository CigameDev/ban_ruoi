using System;
using System.Collections;
using System.Collections.Generic;
using Ludiq.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;


namespace SpaceShip.Core
{
    [System.Serializable]
    public class BindingStatPropertyElement
    {
        // [AssetList(CustomFilterMethod = "FilterItem")]
        // public BaseAbstractItem stat;
        [Filter(typeof(float),typeof(double),typeof(int),Settable = true,Gettable = true,Methods = true,NonPublic = true, Fields =  true,Properties =  true ,Inherited = true,Extension = false)]
        public UnityMember valueFloat;
        [Filter(typeof(float),typeof(double),typeof(int),Settable = true,Gettable = true,Methods = true,NonPublic = true, Fields =  true,Properties =  true ,Inherited = true,Extension = false)]
        public UnityMember owner;

        public IOperation operation;
        public float factor = 1;
        // bool FilterItem(BaseAbstractItem item)
        // {
        //     return item is BaseAbstractItem;
        // }

        public bool valid => owner.isAssigned && valueFloat.isAssigned;
    }


    public class BindingStatProperty : MonoBehaviour,IUpdateData
    {
        public UnityEvent actionBeforeUpdate;
        public BindingStatPropertyElement[] bindingElement;
        [SerializeReference]
        public IOperation operation;
        private void OnEnable()
        {
            foreach (var element in bindingElement)
            {
                element.owner.EnsureReflected();
                element.valueFloat.EnsureReflected();
            }
            UpdateData();
        }

        public void UpdateData()
        {
            if(!gameObject.activeInHierarchy) return;
            actionBeforeUpdate?.Invoke();
            foreach (var element in bindingElement)
            {
                
                if (!element.valid) continue;
                var valueSet = 0f;
                // if (element.owner.methodInfo != null)
                // {
                //     
                //    
                // }
                // else
                // {
                //     valueSet = element.owner.Get<float>() * element.factor;
                // }
                // Debug.Log($"Type Reflect {element.owner.sourceType} / {element.valueFloat.sourceType}");
                if (element.owner.sourceType == UnityMember.SourceType.Method)
                {
                    valueSet = element.owner.GetOrInvoke<float>() * element.factor;
                }
                else
                {
                    valueSet = element.owner.Get<float>() * element.factor;
                }

                if (operation != null)
                {
                    valueSet = operation.GetResult(valueSet);
                }
                element.valueFloat.Set(valueSet);
                // if (element.valueFloat.methodInfo != null)
                // {
                //     element.valueFloat.InvokeOrSet<float>(valueSet);
                // }
                // else
                // {
                //     element.valueFloat.Set(valueSet);
                // }
                // if (element.owner.Get() is IStatContainer)
                // {
                //     element.valueFloat.Set(element.owner.Get<IStatContainer>().GetStatValue(element.stat.ID) *element.factor);
                // }
            }
        }
    }

    public interface IUpdateData
    {
        void UpdateData();
    }

    public interface IOperation 
    {
        float GetResult(float input);
    }

    [System.Serializable]
    public class InputValueAsSecond : IOperation
    {
        public float valueFirst;
        public Operator @operator ;

        public float GetResult(float input)
        {
            switch (@operator)
            {
                case Operator.Plus : return valueFirst + input;
                case Operator.Minus : return valueFirst - input;
                case Operator.Multi : return valueFirst * input;
                case Operator.Divide : return valueFirst / input;
                default: return valueFirst;
            }
        }
    }
    
    [System.Serializable]
    public class InputValueAsFirst : IOperation
    {
        public float valueSecond;
        public Operator @operator ;
        public float valueAfter;

        public float GetResult(float input)
        {
            switch (@operator)
            {
                case Operator.Plus : return input + valueSecond;
                case Operator.Minus : return input - valueSecond;
                case Operator.Multi : return input * valueSecond;
                case Operator.Divide : return input / valueSecond;
                default: return valueSecond;
            }
        }
    }

    public enum Operator
    {
        Plus,
        Minus,
        Multi,
        Divide
    }
}
