using System.Collections.Generic;
using EazyEngine.Core;
using Ilumisoft.VisualStateMachine;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using TMPro;
using UIWidgets;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public interface IMergeData
    {
        public int LevelMerge { get; set; }
    }

    public class InventorySlotUI : ListViewItem, IViewData<SlotInventory>
    {
        public SlotInventoryVariable slotSelectVariable;
        public GameObject content;
        public List<Image> icons;
        public ImageSpritePicker[] ranks;
        public TMP_Text levelText, levelMerge, quantityText;
        public GameObject objNotice;
        public Image iconSlotType;
        public GameObject equipped;

        public Image imgEmpty;

        private SlotInventory _data;

        public SlotInventory Data
        {
            get => _data;
            private set
            {
                if (_data != value)
                {
                    if (_data != null)
                    {
                        _data.OnItemValueChanged -= RefreshData;
                    }
                    _data = value;
                    if (value != null)
                    {
                        _data.OnItemValueChanged += RefreshData;
                    }  
                }
            }
        }

        public EquipmentUIShow equipmentUIShow;
        private IShowItemInfoUI[] _showItemInfoUI;
        public bool mergeMode;
        private IValidateInvSlotState _validateSlotState;
        private bool _isInit;
        public string highlightTrigger;
        public string disableTrigger;
        public string selectedTrigger;
        public StateMachine stateMachine;

        protected override void Awake()
        {
            base.Awake();
            Init();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (Data != null)
            {
                Data.OnItemValueChanged -= RefreshData;
                Data = null;
            }
        }

        private void Init()
        {
            if (_isInit) return;
            _showItemInfoUI = GetComponentsInChildren<IShowItemInfoUI>(true);
            _isInit = true;
        }

        public void SetData(SlotInventory data)
        {
            Init();
            // base.setData(data);

            Data = data;
            
            foreach (var showInfo in _showItemInfoUI)
            {
                if (showInfo.IsCanShowItem(data))
                {
                    showInfo.setData(data);
                }
                else
                {
                    showInfo.Hide();
                }
            }

            /*var itemData = (data.dataExtend as ItemInstance);
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
                equipmentItem = Data.GetItem() as CharacterEquipmentItem,
                level = itemData?.Level ?? 0,
                mode = EquipmentInfoShowMode.Inventory,
                isEquip = itemData?.IsEquip ?? false,
                rarity = itemData?.ItemRarity,
                empty = Data.Empty,
                canMerge = mergeMode ? GameDatabase.Instance.combineCacheData.IsCanMerge(data) : false
            });*/
            ValidateStateItem();
            /*content.gameObject.SetActive(!data.Empty);
            if(imgEmpty!=null) imgEmpty.enabled = data.Empty;
            if (data.Empty)
            {
                return;
            }

            var mainItem = data.GetItem();
            if (mainItem != null)
            {
                if (iconSlotType)
                {
                    if (mainItem is CharacterEquipmentItem itemE)
                    {
                        iconSlotType.sprite = itemE.characterEquipmentSlot.Icon;
                    }
                }

                if (equipped)
                {
                    equipped.gameObject.SetActive(data.dataExtend?.IsEquip ?? false);
                }


                foreach (var icon in icons)
                {
                    icon.sprite = mainItem.Icon;
                }
                quantityText.text = data.quantity.ToString();
                quantityText.gameObject.SetActive(mainItem.weightInventory < 0.5f);
                levelMerge.transform.parent.gameObject.SetActive(false);
                if (data.dataExtend != null)
                {
                    if (data.dataExtend is IMergeData)
                    {
                        levelMerge.transform.parent.gameObject.SetActive(true);
                        levelMerge.text = data.dataExtend.Level.ToString();
                    }

                    levelText.transform.parent.gameObject.SetActive(data.dataExtend.Level >= 1);
                    levelText.text = $"Lv.{data.dataExtend.Level}";
                }

                //Todo Inv: Inventory Rank
                // foreach (var rank in ranks)
                // {
                //     rank.setFrameIndex(Mathf.Max(data.dataExtend?.Rank ?? 0, mainItem.rank));
                // }

                objNotice.SetActive(false);
            }*/
        }

        private void RefreshData()
        {
            SetData(Data);
        }


        public void SelectItem()
        {
            if (Data.Empty) return;
            if (slotSelectVariable)
                slotSelectVariable.Value = Data;
        }


        public void SetValidateSlotState(IValidateInvSlotState validateSlotState)
        {
            _validateSlotState = validateSlotState;
            ValidateStateItem();
        }

        [Button]
        public void ValidateStateItem()
        {
            if (!stateMachine) return;
            if (!string.IsNullOrEmpty(highlightTrigger))
            {
                bool isHighlight = false;
                if (_validateSlotState != null)
                {
                    isHighlight = _validateSlotState.IsHighlight(Data);
                }

                stateMachine.TriggerByLabel((isHighlight ? "" : "off_") + highlightTrigger);
            }


            if (!string.IsNullOrEmpty(disableTrigger))
            {
                bool isDisable = false;
                if (_validateSlotState != null)
                {
                    isDisable = isDisable || !_validateSlotState.IsEnable(Data);
                }

                stateMachine.TriggerByLabel((isDisable ? "" : "off_") + disableTrigger);
            }

            if (!string.IsNullOrEmpty(selectedTrigger))
            {
                bool isSelected = false;
                if (_validateSlotState != null)
                {
                    isSelected = _validateSlotState.IsSelected(Data);
                }


                stateMachine.TriggerByLabel((isSelected ? "" : "off_") + selectedTrigger);
            }
        }
    }

    public interface IValidateInvSlotState
    {
        bool IsEnable(SlotInventory data);
        bool IsSelected(SlotInventory data);
        bool IsHighlight(SlotInventory data);
    }

    public interface IShowItemInfoUI
    {
        bool IsCanShowItem(BaseItem baseItem);
        void setData(BaseItem baseItem);
        bool IsCanShowItem(SlotInventory slotInventory);
        void setData(SlotInventory slotInventory);
        void Hide();
        void Show();
    }
}