using System;
using System.Collections;
using System.Collections.Generic;
using Ludiq.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;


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

        public float factor = 1;
        // bool FilterItem(BaseAbstractItem item)
        // {
        //     return item is BaseAbstractItem;
        // }

        public bool valid => owner.isAssigned && valueFloat.isAssigned;
    }


    public class BindingStatProperty : MonoBehaviour,IUpdateData
    {
        public BindingStatPropertyElement[] bindingElement;

        private void OnEnable()
        {
            UpdateData();
        }

        public void UpdateData()
        {
            foreach (var element in bindingElement)
            {
                
                if (!element.valid) continue;
                element.valueFloat.Set(element.owner.Get<float>() *element.factor);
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
}
