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

namespace SpaceShip.UI
{
    public class EquipmentGradeDownPanel : BaseBox<RewardItemUI, RewardData>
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
                    _btnAction = btnActionAddress.Value.GetComponentInChildren<Button>(true);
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
            BtnAction.onClick.RemoveAllListeners();
            BtnAction.onClick.AddListener(OnCommandAction);
            inventorySlotUI.SetData(slotSelect.Value);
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
            slotSelect.Raise();
            eventCommandCloseDialog.Raise();
        }
    }
}