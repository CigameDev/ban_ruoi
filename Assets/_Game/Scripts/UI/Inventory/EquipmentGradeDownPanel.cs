using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using MEC;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.UI;
using LogicUtils = LoogLib.Utils.LogicUtils;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

namespace SpaceShip.UI
{
    public class EquipmentGradeDownPanel : BaseBox<RewardItemUI, RewardData>
    {
        public SlotInventoryVariable slotSelect;
        public InventorySlotUI inventorySlotUI;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostConfigVariable;
        public EquipmentDownGradeConfigData downGradeConfigData;
        private SlotInventory _data;
        public GameObjectVariable btnActionAddress;
        private Button _btnAction;
        private string _rarityId;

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

            List<RewardData> dataSource = new List<RewardData>();

            IExtendData newDataExtend = new ItemInstance();

            if (_data.dataExtend.Level > 1)
            {
                var levelDownReward = upgradeCostConfigVariable.GetListPriceFromAndToLevel(
                    _data.GetItem() as CharacterEquipmentItem,
                    0,
                    _data.dataExtend.Level);

                
                if (levelDownReward != null && levelDownReward.Count > 0)
                {
                    newDataExtend = (IExtendData)SerializationUtility.CreateCopy(_data.dataExtend);
                    newDataExtend.Level = 1;

                    dataSource = levelDownReward.Select(x => new RewardData()
                    {
                        reward = new ItemInventoryReward()
                        {
                            item = x.item,
                            amount = x.amount,
                            extendData = x.item is CharacterEquipmentItem ? newDataExtend : null
                        }
                    }).ToList();
                }
            }

            var downGradeBlueprint = downGradeConfigData.GetDesiredBlueprintItem(_data);
            if (downGradeBlueprint != null)
            {
                newDataExtend.Rarity = (downGradeBlueprint.item as EquipmentBlueprintItem)?.rarity.ID;
                _rarityId = newDataExtend.Rarity;

                dataSource.Add(new RewardData()
                {
                    reward = new ItemInventoryReward()
                    {
                        item = downGradeBlueprint.item,
                        amount = downGradeBlueprint.amount,
                        extendData = downGradeBlueprint.item is CharacterEquipmentItem ? newDataExtend : null
                    }
                });
            }

            DataSource = dataSource;
            
            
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
            var oldData = (IExtendData)SerializationUtility.CreateCopy(slotSelect.Value.dataExtend);
            slotSelect.Value.dataExtend.Level = 1;
            slotSelect.Value.dataExtend.Rarity = _rarityId;
            slotSelect.Value.OnItemChangeValueAction();
            
            Inventory.onInventoryChangeEvent.Invoke(new BehaviorInventoryEvent()
            {
                behaviorType = BehaviorType.DataChanged,
                currentSlot = slotSelect.Value,
                inventory = slotSelect.Value.MainInventory,
                previousQuantity = slotSelect.Value.quantity,
                oldData = oldData
            });
            GameDatabase.Instance.playerDataVariable.Raise();
            eventCommandCloseDialog.Raise();
        }
    }
}