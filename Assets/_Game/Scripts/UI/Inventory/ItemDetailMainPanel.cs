using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using EazyEngine.Core;
using EazyEngine.UI;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    [System.Serializable]
    public struct ShowItemDetailEvent
    {
        public SlotInventory slot;
        public BaseItem item;
    }


    [System.Serializable]
    public struct CategoryItemDetail
    {
        public CategoryItem CategoryItem;
        public ItemDetailBasePanel itemDetailPanel;
    }

    public class ItemDetailMainPanel : MonoBehaviour, MMEventListener<ShowItemDetailEvent>
    {
        public CategoryItemDetail[] panels;
        public BaseItemDetailPanel defaultSlotPanel;
        public AbstractItemDetailPanel defaultAbstractPanel;
        public SlotInventoryVariable selectViewDetailVariable;

        private void OnEnable()
        {
            MMEventManager.AddListener(this);
            selectViewDetailVariable.AddListener(OnSelectViewDetail);
        }

        private void OnSelectViewDetail()
        {
            ShowDetail(selectViewDetailVariable.Value);                      
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
            selectViewDetailVariable.RemoveListener(OnSelectViewDetail);
        }

        private void ShowDetail(SlotInventory target)
        {
            foreach (var panel in panels)
            {
                if (target != null)
                {
                    if (panel.CategoryItem == target.GetItem().category)
                    {
                        panel.itemDetailPanel.container.show();
                        panel.itemDetailPanel.SetData(target);
                  
                        return;
                    }
                }
                /*else if (eventType.item)
                {
                    if (panel.CategoryItem == eventType.item.category)
                    {
                        panel.itemDetailPanel.container.show();
                        panel.itemDetailPanel.SetData(eventType.item);
                     
                        return;
                    }
                }*/
            }

            if (target != null)
            {
                defaultSlotPanel.container.show();
                defaultSlotPanel.SetData(target);
              
            }
            /*else if (eventType.item)
            {
                defaultAbstractPanel.container.show();
                defaultAbstractPanel.SetData(eventType.item);
        
            }*/
        }

        public void OnMMEvent(ShowItemDetailEvent eventType)
        {
            ShowDetail(eventType.slot);            
        }
    }
}