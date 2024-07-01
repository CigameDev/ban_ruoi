using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using EazyEngine.Core;
using EazyEngine.UI;
using MoreMountains.Tools;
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

        private void OnEnable()
        {
            MMEventManager.AddListener(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
        }

        public void OnMMEvent(ShowItemDetailEvent eventType)
        {
            foreach (var panel in panels)
            {
                if (eventType.slot != null)
                {
                    if (panel.CategoryItem == eventType.slot.GetItem().category)
                    {
                        panel.itemDetailPanel.container.show();
                        panel.itemDetailPanel.SetData(eventType.slot);
                  
                        return;
                    }
                }
                else if (eventType.item)
                {
                    if (panel.CategoryItem == eventType.item.category)
                    {
                        panel.itemDetailPanel.container.show();
                        panel.itemDetailPanel.SetData(eventType.item);
                     
                        return;
                    }
                }
            }

            if (eventType.slot != null)
            {
                defaultSlotPanel.container.show();
                defaultSlotPanel.SetData(eventType.slot);
              
            }
            else if (eventType.item)
            {
                defaultAbstractPanel.container.show();
                defaultAbstractPanel.SetData(eventType.item);
        
            }
        }
    }
}