using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.UI
{
    public class RewardItemUI : BaseItem<RewardData>
    {
        private bool _isInit;
        private IShowItemInfoUI[] _showItemInfoUI;

        protected void Awake()
        {
            Init();
        }

        private void Init()
        {
            if (_isInit) return;
            _showItemInfoUI = GetComponentsInChildren<IShowItemInfoUI>(true);
            _isInit = true;
        }

        public override void setData(RewardData data)
        {
            Init();
            base.setData(data);
            bool isShow = false;
            BaseItem item = null;
            if (data.reward is PackageReward packageReward)
            {
                foreach (var showInfo in _showItemInfoUI)
                {
                    if (!isShow && showInfo.IsCanShowItem(packageReward.item))
                    {
                        showInfo.setData(new SlotInventory()
                        {
                            item = packageReward.item.ID, quantity = packageReward.Amount
                        });
                        isShow = true;
                    }
                    else
                    {
                        showInfo.Hide();
                    }
                }
            }

            else if (data.reward is ItemInventoryReward inventoryReward)
            {
                foreach (var showInfo in _showItemInfoUI)
                {
                    if (!isShow && showInfo.IsCanShowItem(inventoryReward.item))
                    {
                        showInfo.setData(new SlotInventory()
                        {
                            item = inventoryReward.item.ID, quantity = inventoryReward.Amount,
                            dataExtend = inventoryReward.extendData
                        });
                        isShow = true;
                    }
                    else
                    {
                        showInfo.Hide();
                    }
                }
            }
        }
    }


    [Serializable]
    public class RewardData
    {
        public IReward reward;
    }
}