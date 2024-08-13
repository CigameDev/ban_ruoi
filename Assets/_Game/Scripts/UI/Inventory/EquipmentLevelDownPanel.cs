using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using MEC;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.UI;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;
using LogicUtils = LoogLib.Utils.LogicUtils;

namespace SpaceShip.UI
{
    public class EquipmentLevelDownPanel : BaseBox<RewardItemUI, RewardData>
    {
        public SlotInventoryVariable slotSelect;
        public InventorySlotUI inventorySlotUI;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostConfigVariable;
        private SlotInventory _data;
        public GameObjectVariable btnActionAddress;
        private Button _btnAction;

        private Button BtnAction
        {
            get
            {
                if (_btnAction == null)
                {
                    if (!LogicUtils.IsSOVariableEmpty(btnActionAddress))
                    {
                        _btnAction = btnActionAddress.Value.GetComponentInChildren<Button>(true);
                    }
                }

                return _btnAction;
            }
        }
        public GameEvent eventCommandCloseDialog;
        private void OnEnable()
        {
            SetData();
        }

        private void OnDisable()
        {
            if (BtnAction)
            {
                BtnAction.onClick.RemoveListener(OnCommandAction);
                BtnAction.gameObject.Show(false);
            }
        }

        private void SetData()
        {
            BtnAction?.onClick.RemoveAllListeners();
            BtnAction?.onClick.AddListener(OnCommandAction);
            inventorySlotUI.SetData(slotSelect.Value);
            _data = slotSelect.Value;
            var cost = upgradeCostConfigVariable.GetListPriceFromAndToLevel(_data.GetItem() as CharacterEquipmentItem,
                0, _data.dataExtend.Level);

            if (cost != null && cost.Count > 0)
            {
                var newDataExtend = (IExtendData)SerializationUtility.CreateCopy(_data.dataExtend);
                newDataExtend.Level = 1;
                DataSource = cost.Select(x => new RewardData()
                {
                    reward = new ItemInventoryReward()
                    {
                        item = x.item,
                        amount = x.amount,
                        extendData = x.item is CharacterEquipmentItem ? newDataExtend : null
                    }
                }).ToList();
            }
            else
            {
                DataSource = new List<RewardData>();
            }

            Timing.CallDelayed(0f, Segment.EndOfFrame, () =>
            {
                if (BtnAction)
                {
                    BtnAction.interactable = DataSource.Count > 0;
                    BtnAction.gameObject.Show(true);
                }
            });
        }

        private void OnCommandAction()
        {
            Debug.Log("Action");
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(new PopupInfoRewards()
            {
                saveType = RewardClaimTiming.Immediate,
                rewards = DataSource.Select(x => x.reward).ToList()
            });
            slotSelect.Value.dataExtend.Level = 1;
            slotSelect.Value.OnItemChangeValueAction();
            GameDatabase.Instance.playerDataVariable.Raise();
            eventCommandCloseDialog.Raise();
        }
    }
}