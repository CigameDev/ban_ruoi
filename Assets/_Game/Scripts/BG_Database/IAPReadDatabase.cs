using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.UI;
using ZUnityIAP;

namespace SpaceShip.BG_Database
{
    [CreateAssetMenu(
       fileName = "IAPReadDatabase.asset",
       menuName = "Database Load Data Handler/IAPReadDatabase",
       order = 120)]
    public class IAPReadDatabase : SerializedScriptableObject
    {
        public ListIAPItemVariable listIAPItemVariable;
        private const string NonConsumable = "NonConsumable";
        private const string Consumable = "Consumable";

#if UNITY_EDITOR
        //[Button]
        public void LoadData()
        {
            listIAPItemVariable.Value.items.Clear();
            listIAPItemVariable.nonConsumable.Clear();
            listIAPItemVariable.consumable.Clear();

            var iapItems = new List<IAPItem>();
            var entities = Bgdb_IAPData.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
            foreach( var entity in entities )
            {
                IAPItem newIAPItem = new IAPItem();
                newIAPItem.IdProduct = entity.Bgdb_Idproduct;
                newIAPItem.key = entity.Bgdb_Key;
                newIAPItem.rewards = entity.Bgdb_Rewards;
                newIAPItem.price = entity.Bgdb_Price;
                newIAPItem.discount = entity.Bgdb_Discount;
                newIAPItem.priceReal = entity.Bgdb_PriceReal;
                newIAPItem.typeIAP = entity.Bgdb_TypeIAP;
                string key = entity.Bgdb_Key;
                if(newIAPItem.typeIAP == NonConsumable)
                {
                    listIAPItemVariable.nonConsumable.Add(newIAPItem.IdProduct);
                }
                else if(newIAPItem.typeIAP == Consumable)
                {
                    listIAPItemVariable.consumable.Add(newIAPItem.IdProduct);
                }
                iapItems.Add(newIAPItem);
            }

            listIAPItemVariable.Value.items = iapItems.ToList();
            EditorUtility.SetDirty(listIAPItemVariable);
            AssetDatabase.SaveAssetIfDirty(listIAPItemVariable);
        }
#endif
    }

}