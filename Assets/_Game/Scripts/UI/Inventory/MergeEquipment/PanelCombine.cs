using System;
using System.Collections.Generic;
using System.Linq;
using com.ootii.Geometry;
using DG.Tweening;
using EazyEngine.UI;
using Ilumisoft.VisualStateMachine;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UIWidgets;
using UIWidgets.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using Tween = PrimeTween.Tween;

namespace SpaceShip.UI
{
    public class PanelCombine : ListViewCustom<InventorySlotUI, SlotInventory>, IValidateInvSlotState
    {
        public SlotInventoryVariable slotSelect;
        public SlotMergeItemUI mainMerge;
        public SlotMergeItemUI[] requireMerge;
        public SlotMergeItemUI resultMerge;
        public SlotMergeItemUI successResultMerge;
        public UIElement successPanel;
        public Image circleFill;
        public Button btnCombine;
        public MMF_Player startAnimationMerge;
        public StateMachine stateMachine;

        // public UIElement tapToContinue, tapToClose;
        public TMP_Text[] resultMergeName;


        public MyDropdown myDropdownFilter;
        private Dictionary<string, List<SlotInventory>> _cacheBySlot;
        private string _sortModeKey;
        private ISortInventory _sortMethod;
        private RecipeController _recipeController;
        public UIElement materialPanelGroup;
        public Transform[] materialPanelMode;
        public DisplayStatsBox[] displayStatsBoxes;
        public bool IsMergeReady => _recipeController?.IsReadyMerge() ?? false;


        private ItemRarity maxRarity;

        public ItemRarity MaxRarity
        {
            get
            {
                if (maxRarity == null)
                {
                    maxRarity = GameDatabase.Instance.GetItems<ItemRarity>().OrderBy(x => x.level).Last();
                }

                return maxRarity;
            }
        }

        public string SortMethodSelect
        {
            set
            {
                _sortModeKey = value;
                if (sortDict.TryGetValue(_sortModeKey, out var selectMethod))
                {
                    _sortMethod = selectMethod;
                }

                DataSource.Comparison = Comparison;
            }
        }

        private ISortInventory SortMethod
        {
            get
            {
                if (_sortMethod == null)
                {
                    _sortMethod = new InventorySortMergeRarity();
                }

                return _sortMethod;
            }
        }

        private Dictionary<string, ISortInventory> sortDict =
            new Dictionary<string, ISortInventory>()
            {
                { "", new InventorySortMergeRarity() },
                { "default", new InventorySortMergeRarity() },
            };

        private string _filterItem;

        // public DisplayBoosterStatUpRank boxDisplayBooster;
        // public ItemDisplayBoosterUpRank mainStat;
        // public Button btnAgain;
        private List<CharacterEquipmentSlot> allSlots;

        public void ReCombine()
        {
            GetComponent<UIElement>().close(true);
            GetComponent<UIElement>().show(true);
        }


        protected override void Awake()
        {
            base.Awake();
            var listOption2 = new List<MyDropdownData>();
            allSlots = GameDatabase.Instance.GetItems<CharacterEquipmentSlot>().ToList();
            listOption2.Add(new MyDropdownData() { selected = true, text = "All" });
            foreach (var s in allSlots)
            {
                listOption2.Add(new MyDropdownData() { selected = false, text = s.Name });
            }

            myDropdownFilter.SetData(listOption2);
        }

        public void OnChangeFilter2(int indexFilter)
        {
            _filterItem = indexFilter == 0 ? string.Empty : allSlots[indexFilter - 1].ID;
            SelectSlot();
        }

        protected override void OnEnable()
        {
            _cacheBySlot = null;
            base.OnEnable();
            IsEquip = false;
            SelectSlot();
            slotSelect.AddListener(SelectSlot);

            ItemsEvents.PointerClick.AddListener(ClickItem);
        }

        private void ClickItem(int index, ListViewItem arg1, PointerEventData arg2)
        {
            WrapSelectItem(index);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            foreach (var req in requireMerge)
            {
                if (req.Data.GetItem() is EquipmentBlueprintItem)
                {
                    req.Data.quantity += 1;
                }
            }

            slotSelect.RemoveListener(SelectSlot);
            ItemsEvents.PointerClick.RemoveListener(ClickItem);
        }


        public void Again()
        {
            GetComponent<UIElement>().close(true);
            GetComponent<UIElement>().show(true);
        }

        private void RemoveCache(SlotInventory slotRemove)
        {
            var slotId = slotRemove.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID;
            _cacheBySlot[slotId].Remove(slotRemove);
        }

        private void AddCache(SlotInventory slotAdd)
        {
            var slotId = slotAdd.GetItem<CharacterEquipmentItem>().characterEquipmentSlot.ID;
            _cacheBySlot.TryAdd(slotId,
                new List<SlotInventory>());
            _cacheBySlot[slotId].Add(slotAdd);
        }

        [Button]
        public void SelectSlot()
        {
            List<SlotInventory> slots = null;
            SlotInventory mainSlot = null;
            if (_cacheBySlot == null)
            {
                _cacheBySlot = new Dictionary<string, List<SlotInventory>>();
                slots = new List<SlotInventory>();
                InventoryPanel inventoryPanel = FindObjectOfType<InventoryPanel>();
                var equipmentSlotUis = EquipmentSlot.equipmentSlot;
                foreach (var slot in equipmentSlotUis)
                {
                    if (slot.SlotInventory != null && slot.SlotInventory.dataExtend != null)
                    {
                        AddSlotToShow(slot.SlotInventory, slots);
                    }
                }

                var allItems = inventoryPanel.DataSource.Where(x => !x.Empty);

                foreach (var item in allItems)
                {
                    // var slot = inventoryPanel.DataSource[i];

                    AddSlotToShow(item, slots);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(_filterItem))
                {
                    slots = _cacheBySlot.SelectMany(pair => pair.Value).ToList();
                }
                else
                {
                    slots = _cacheBySlot[_filterItem];
                }
            }

            _recipeController = null;
            (SortMethod as InventorySortMergeRarity)?.SetRecipeMergeCtrl(_recipeController);
            btnCombine.gameObject.Show(false);
            stateMachine.TriggerByLabel("merge_unready");

            // slots.RemoveAll(x => x.dataExtend != null && x.dataExtend.Rank == 4);
            // if (slots.Count < 4)
            // {
            //     var emptyCount = 4 - slots.Count;
            //     for (int i = 0; i < emptyCount; ++i)
            //     {
            //         slots.Add(new SlotInventory()
            //         {
            //             Empty = true
            //         });
            //     }
            // }
            // containerListWeapon.show(true);
            // statPanel.close(true);
            // slots.RemoveAll(x => x == mainSlot);
            DataSource = slots.ToObservableList();
            DataSource.Comparison = Comparison;

            resultMerge.setData(new SlotInventory()
            {
                Empty = true,
            });
            mainMerge.setData(new SlotInventory()
            {
                Empty = true
            });
            for (int i = 0; i < requireMerge.Length; ++i)
            {
                requireMerge[i].setData(new SlotInventory()
                {
                    Empty = true
                });
            }

            mainMerge.transform.localScale = Vector3.one;
            mainMerge.transform.localPosition = Vector3.zero;
            ResetStateRectTransform(mainMerge.GetComponent<RectTransform>());
            mainMerge.gameObject.SetActive(true);

            IExtendData upgradeData = null;
            resultMerge.GetOrAddComponent<CanvasGroup>().alpha = 0.5f;

            materialPanelGroup.close();
            stateMachine.TriggerByLabel("default");

            /*upgradeData = (IExtendData)SerializationUtility.CreateCopy(mainSlot.dataExtend);
            // upgradeData.Rank++;


            if (mainSlot != null)
            {
                for (int i = 0; i < requireMerge.Length; ++i)
                {
                    if (i == 0)
                    {
                        requireMerge[i].setData(mainSlot);
                    }
                    else
                    {
                        requireMerge[i].setData(new SlotInventory()
                        {
                            Empty = true
                        });
                        requireMerge[i].container.close(true);
                    }

                    requireMerge[i].gameObject.SetActive(true);
                }


                var highestLevel = requireMerge.Max(x => x.Data.dataExtend != null ? x.Data.dataExtend.Level : 0);
                upgradeData.Level = highestLevel;
                resultMerge.setData(new SlotInventory()
                {
                    item = mainSlot.item,
                    quantity = 1,
                    category = mainSlot.category,
                    Empty = false,
                    dataExtend = upgradeData
                });
                resultMerge.GetOrAddComponent<CanvasGroup>().alpha = 0.5f;
            }
            else
            {
                resultMerge.setData(new SlotInventory()
                {
                    Empty = true,
                });
                for (int i = 0; i < requireMerge.Length; ++i)
                {
                    requireMerge[i].setData(new SlotInventory()
                    {
                        Empty = true
                    });
                    requireMerge[i].container.close(true);

                    requireMerge[i].gameObject.SetActive(true);
                }
            }

            var countActive = requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length;*/
            /*circleFill.fillAmount = (float)countActive / (float)requireMerge.Length;
            if (countActive >= requireMerge.Length)
            {
                circleFill.material.SetFloat("_DistortAmount", 0.05f);
                circleFill.material.SetFloat("_Glow", 2);
            }
            else
            {
                circleFill.material.SetFloat("_DistortAmount", 0);
                circleFill.material.SetFloat("_Glow", 0);
            }*/

            RegisterHandleStateAllItem();
        }

        private void AddSlotToShow(SlotInventory slot, List<SlotInventory> slots)
        {
            if (!IsEquipmentValid(slot)) return;
            AddCache(slot);
            slots.Add(slot);
        }

        private bool IsEquipmentValid(SlotInventory slot)
        {
            if (slot.GetItem() is CharacterEquipmentItem && (slot.dataExtend as ItemInstance).ItemRarity == MaxRarity)
            {
                //max level
                return false;
            }

            return true;
        }

        private void RegisterHandleStateAllItem()
        {
            foreach (var item in Items)
            {
                item.GetComponent<InventorySlotUI>().SetValidateSlotState(this);
            }
        }


        private int Comparison(SlotInventory x, SlotInventory y)
        {
            return SortMethod.Comparison(x, y);
        }

        public override ObservableList<SlotInventory> DataSource
        {
            get { return base.DataSource; }
            set
            {
                value.RemoveAll(x => x.Empty);
                if (value.Count < 4)
                {
                    var emptyCount = 4 - value.Count;
                    for (int i = 0; i < emptyCount; ++i)
                    {
                        value.Add(new SlotInventory() { Empty = true });
                    }
                }

                base.DataSource = value;
                var activeItems = Items;
                foreach (var item in activeItems)
                {
                    item.transform.localScale = Vector3.one;
                }
            }
        }

        private SlotInventory _unSelectMemory;

        private bool _isEquip;

        private bool IsEquip
        {
            get { return _isEquip; }
            set
            {
                Debug.Log($"Equip Set Value {value}");
                _isEquip = value;
            }
        }

        public void UnSelectItem(SlotMergeItemUI slot)
        {
            _unSelectMemory = slot.Data;
            if (slot.Data.Empty)
            {
                return;
            }


            var dataRemove = slot.Data;


            slot.setData(new SlotInventory()
            {
                Empty = true
            });
            if (slot == mainMerge)
            {
                ResetSelect();
                ScrollToAnimated(_lastPos);
            }
            else
            {
                slot.setData(_recipeController.GetPreviewMaterial(_recipeController.GetIndexMaterial(dataRemove)));
                _recipeController.UnFillRequirement(dataRemove);
                if (dataRemove.GetItem() is EquipmentBlueprintItem)
                {
                    dataRemove.quantity += 1;
                }
                //remove material

                RefreshAllItem();
            }

            btnCombine.gameObject.Show(IsMergeReady);
            stateMachine.TriggerByLabel(IsMergeReady ? "merge_ready" : "merge_unready");
        }

        public void ResetSelect()
        {
            //remove main
            foreach (var mat in requireMerge)
            {
                if (mat.Data.Empty) continue;
                mat.setData(new SlotInventory()
                {
                    Empty = true
                });
            }

            _recipeController = null;
            (SortMethod as InventorySortMergeRarity)?.SetRecipeMergeCtrl(null);
            SelectSlot();
            ShowResult();
        }


        public void OnDoneUnSelectItem(SlotMergeItemUI slot)
        {
            if (_unSelectMemory == null) return;
            if (_unSelectMemory.dataExtend.IsEquip)
            {
                IsEquip = false;
            }

            DataSource.Add(_unSelectMemory);
            _unSelectMemory = null;
            //        DataSource = DataSource;

            // btnCombine.gameObject.SetActive(false);
            var countActive = requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length;
            Tween.UIFillAmount(circleFill, (float)countActive / (float)requireMerge.Length, 0.2f);
            //    circleFill.fillAmount = (float)countActive / (float)requireMerge.Length;
            if (countActive == 2 && slot == requireMerge[1])
            {
                var scale = circleFill.transform.localScale;
                scale.x = -1;
                circleFill.transform.localScale = scale;
            }
            else
            {
                var scale = circleFill.transform.localScale;
                scale.x = 1;
                circleFill.transform.localScale = scale;
            }

            if (countActive >= requireMerge.Length)
            {
                circleFill.material.SetFloat("_DistortAmount", 0.05f);
                circleFill.material.SetFloat("_Glow", 2);
            }
            else
            {
                circleFill.material.SetFloat("_DistortAmount", 0);
                circleFill.material.SetFloat("_Glow", 0);
            }

            // if(countActive )
            /*if (allWeapon)
            {
                if (countActive <= 0)
                {
                    Invoke(nameof(UpdateAllList), 0.01f);
                }
            }
            else
            {
                Invoke(nameof(UpdateList), 0.01f);
            }*/
        }

        [Button]
        private void SetPosTest(float pos)
        {
            ScrollRect.verticalNormalizedPosition = pos;
        }

        private int _lastPos;

        protected void WrapSelectItem(int index)
        {
            cacheSlotSelect = null;
            bool isSelectMain = IsSelectMain;
            var itemSelect = GetItemComponent(index);
            int selectedIndex = index;
            if (CheckCanPerformAction(itemSelect))
            {
                var target = isSelectMain ? mainMerge : requireMerge.Find(x => x.Data.Empty);
                MoveSlotToPos(itemSelect.Data, itemSelect.transform, target.transform, () =>
                {
                    SelectItem(itemSelect);
                    if (cacheSlotSelect != null)
                    {
                        if (isSelectMain)
                        {
                            OnSelectMainMerge(selectedIndex);
                        }
                    }
                });
                return;
            }

            SelectedIndices.Remove(index);
            SelectedIndex = -1;
        }

        private void OnSelectMainMerge(int index)
        {
            _lastPos = index;
            ScrollToAnimated(0);
            RemoveList(cacheSlotSelect);

            foreach (var resultNameTxt in resultMergeName)
            {
                resultNameTxt.text = cacheSlotSelect.GetItem().Name;
                // resultNameTxt.color = (cacheSlotSelect.dataExtend as ItemInstance)?.ItemRarity.Color ?? Color.white;
            }

            var blueprint = GameDatabase.Instance.combineCacheData.GetBlueprintMatch(_recipeController);
            if (blueprint != null)
            {
                DataSource.Add(blueprint); // add blueprints
            }

            var totalMat = _recipeController.TotalMaterial;
            var activeMatPanel = materialPanelMode[totalMat - 1];
            requireMerge = activeMatPanel.GetComponentsInChildren<SlotMergeItemUI>(true);

            for (int i = 0; i < requireMerge.Length; i++)
            {
                requireMerge[i].transform.localScale = Vector3.one;
                requireMerge[i].transform.localPosition = Vector3.zero;
                ResetStateRectTransform(requireMerge[i].GetComponent<RectTransform>());
                requireMerge[i].gameObject.SetActive(i < _recipeController.TotalMaterial);
                if (i < _recipeController.TotalMaterial)
                {
                    requireMerge[i].setData(_recipeController.GetPreviewMaterial(i));
                }
            }

            foreach (var matTrans in materialPanelMode)
            {
                matTrans.gameObject.SetActive(matTrans == activeMatPanel);
            }


            CalculateStatsChange();
            // if (selectMaterialMode) selectMaterialMode.gameObject.SetActive(true);
            materialPanelGroup.show();
            stateMachine.TriggerByLabel(
                $"result_tier_{(resultMerge.Data.dataExtend as ItemInstance).ItemRarity.itemRarityTier.level}");
            stateMachine.TriggerByLabel("select");
        }

        private void ResetStateRectTransform(RectTransform rectTransform)
        {
            // Set anchors to stretch in all directions
            rectTransform.anchorMin = new Vector2(0, 0); // Bottom left corner
            rectTransform.anchorMax = new Vector2(1, 1); // Top right corner

            // Set offsets to zero
            rectTransform.offsetMin = new Vector2(0, 0); // Left and bottom offsets
            rectTransform.offsetMax = new Vector2(0, 0); // Right and top offsets
        }

        public PlaneDataVariable planeDataVariable;
        public StatsInfoConfigVariable statsInfoConfigVariable;
        public EquipmentUpgradeConfigVariable upgradeByRarityInfo;

        private void CalculateStatsChange()
        {
            var statInfoList = new List<StatItemData>();

            var levelChange = new StatItemData();
            levelChange.texts.Add($"Max Level");
            levelChange.texts.Add($"{GetMaxLevelPotential(mainMerge.Data)}");
            levelChange.texts.Add($"{GetMaxLevelPotential(resultMerge.Data)}");
            statInfoList.Add(levelChange);

            var statsMaterial = GetStatInfoDisplay(mainMerge.Data);
            var statsResult = GetStatInfoDisplay(resultMerge.Data);
            var newStats = new StatItemData();
            newStats.icons.Add(statsMaterial.icons[0]);
            newStats.texts.Add(statsMaterial.texts[0]);
            newStats.texts.Add(statsMaterial.texts[1]);
            newStats.texts.Add(statsResult.texts[1]);
            statInfoList.Add(newStats);

            var characterEqmItem = resultMerge.Data.GetItem<CharacterEquipmentItem>();

            if (characterEqmItem != null && resultMerge.Data.dataExtend is ItemInstance itemInstance)
            {
                var rarityTierLevel = itemInstance.ItemRarity.level;
                var equipmentStatData = planeDataVariable.GetEquipmentStatData(characterEqmItem, rarityTierLevel);
                if (equipmentStatData != null)
                {
                    var statModifier = planeDataVariable.CalculateEquipmentStat(characterEqmItem, itemInstance, false);
                    var statValue = equipmentStatData.valueModified.GetValueInString();
                    var result = statModifier.statType.GetStatNameWithValue(statValue);
                    var unlockSkill = new StatItemData();
                    unlockSkill.texts.Add("Unlock Skill");
                    unlockSkill.texts.Add($"{result}");
                    statInfoList.Add(unlockSkill);
                }
            }

            //show stats preview
            foreach (var statsBox in displayStatsBoxes)
            {
                statsBox.setData(statInfoList);
            }
        }

        private int GetMaxLevelPotential(SlotInventory slotInventory)
        {
            var itemInfo = (slotInventory.dataExtend as ItemInstance);
            var dataStats =
                upgradeByRarityInfo.Value.FindMaxStatsData(slotInventory.GetItem() as CharacterEquipmentItem,
                    itemInfo.ItemRarity);
            return dataStats.maxLevel;
        }

        private StatItemData GetStatInfoDisplay(SlotInventory slotInventory)
        {
            var statInfo = new StatItemData();
            var mod = planeDataVariable.CalculateEquipmentStat(slotInventory.GetItem() as CharacterEquipmentItem,
                slotInventory.dataExtend as ItemInstance, false);
            var finalValue = mod?.Value ?? 0f;
            statInfo.texts.Add(statsInfoConfigVariable.GetInfo(mod).statName);
            statInfo.texts.Add(StringUtils.convertMoneyAndAddText((long)finalValue));
            statInfo.icons.Add(statsInfoConfigVariable.GetSpriteStat(mod));
            return statInfo;
        }


        protected SlotInventory cacheSlotSelect;

        private bool IsSelectMain => mainMerge.Data?.Empty ?? true;

        private bool CheckCanPerformAction(object item)
        {
            var slotItem = (InventorySlotUI)item;

            bool isMainSelect = IsSelectMain;

            if ((slotItem.Data.dataExtend as ItemInstance)?.IsEquip ?? false)
            {
                NotiPanel.instance.SpawnNotiI2(I2Constants.MERGE_EQUIPPED_NOTI);
                return false;
            }

            if (_recipeController != null)
            {
                if (!_recipeController.IsCanUseMerge(slotItem.Data)) return false;
                if (slotItem.Data.GetItem() is CharacterEquipmentItem && IsSelected(slotItem.Data)) return false;
            }


            var emptySlot = isMainSelect ? mainMerge : requireMerge.Find(x => x.Data.Empty);
            if (emptySlot == null) return false;

            return true;
        }

        public void SelectItem(object item)
        {
            var slotItem = (InventorySlotUI)item;

            bool isMainSelect = IsSelectMain;

            var emptySlot = isMainSelect ? mainMerge : requireMerge.Find(x => x.Data.Empty);
            if (isMainSelect)
            {
                // SelectSlot();
                _recipeController = GameDatabase.Instance.combineCacheData.GetRecipeCtrl(slotItem.Data);
                var sortMethod = SortMethod;
                (sortMethod as InventorySortMergeRarity)?.SetRecipeMergeCtrl(_recipeController);
                ShowResult();
            }
            else
            {
                _recipeController.FillRequirement(slotItem.Data);
            }

            if (emptySlot != null)
            {
                if (slotItem.Data.dataExtend.IsEquip)
                {
                    IsEquip = true;
                }

                emptySlot.setData(slotItem.Data);

                slotItem.ValidateStateItem();

                cacheSlotSelect = slotItem.Data;
                if (slotItem.Data.GetItem() is EquipmentBlueprintItem)
                {
                    slotItem.Data.quantity -= 1;
                    slotItem.SetData(slotItem.Data); //refresh
                }

                RefreshAllItem();
            }


            btnCombine.gameObject.Show(IsMergeReady);
            stateMachine.TriggerByLabel(IsMergeReady ? "merge_ready" : "merge_unready");

            // if (requireMerge[0].Data.Empty)
            // {
            //     UpdateAllList();
            // }
            // else
            // {
            //     
            // }
            //   Invoke(nameof(UpdateList),0.01f);
        }

        private void RefreshAllItem()
        {
            foreach (var uiItem in Items)
            {
                var invUI = uiItem.GetComponent<InventorySlotUI>();
                invUI.SetData(invUI.Data);
            }
        }

        private void ShowResult()
        {
            if (_recipeController == null)
            {
                resultMerge.setData(new SlotInventory()
                {
                    Empty = true
                });
            }
            else
            {
                resultMerge.setData(_recipeController.GetPreviewData());
            }
        }

        void RemoveList(SlotInventory slot)
        {
            DataSource.Remove(slot);
            UpdateList();
        }

        void UpdateAllList()
        {
            if (!requireMerge[0].Data.Empty)
            {
                BaseInventoryPanel inventoryPanel = FindObjectOfType<InventoryPanel>();
                // DataSource = inventoryPanel.DataSource.FindAll(x =>!x.Empty && x.dataExtend != null&&x.category == requireMerge[0].Data.category&&
                //                                              x.dataExtend.Rank == requireMerge[0].Data.dataExtend.Rank && !x.dataExtend.IsEquip && requireMerge.Find(y=>y.Data == x) == null).ToObservableList();
                var slots = new List<SlotInventory>();

                for (int i = 0; i < inventoryPanel.DataSource.Count; ++i)
                {
                    var x = inventoryPanel.DataSource[i];
                    if (!inventoryPanel.DataSource[i].dataExtend.IsEquip &&
                        requireMerge.Find(y => y.Data == inventoryPanel.DataSource[i]) == null &&
                        x.category == requireMerge[0].Data.category
                        // && x.dataExtend.Rank == requireMerge[0].Data.dataExtend.Rank  
                       )
                        slots.Add(inventoryPanel.DataSource[i]);
                }

                DataSource = slots.ToObservableList();
                DataSource.Comparison = Comparison;
            }
            else
            {
                var slots = new List<SlotInventory>();
                BaseInventoryPanel inventoryPanel = FindObjectOfType<InventoryPanel>();
                for (int i = 0; i < inventoryPanel.DataSource.Count; ++i)
                {
                    if (!inventoryPanel.DataSource[i].dataExtend.IsEquip &&
                        requireMerge.Find(y => y.Data == inventoryPanel.DataSource[i]) == null
                        // && inventoryPanel.DataSource[i].dataExtend.Rank < 4
                       )
                        slots.Add(inventoryPanel.DataSource[i]);
                }

                DataSource = slots.ToObservableList();
            }

            UpdateList();
        }

        void UpdateList()
        {
            /*if (!requireMerge[0].Data.Empty)
            {
                var sorted = requireMerge.ToList().FindAll(x => !x.Data.Empty && x.Data.dataExtend != null)
                    .OrderBy(x => x.Data.dataExtend.Level);
                var highestLevel = sorted.ElementAt(sorted.Count() - 1).Data.dataExtend.Level;
                if (allWeapon)
                {
                    resultMerge.setData(new SlotInventory()
                    {
                        dataExtend = new ItemInstance()
                        {
                            // rank = requireMerge[0].Data.dataExtend.Rank + 1,
                            levelItem = highestLevel
                        }
                    });
                }
                else
                {
                    var mainSlot = requireMerge[0].Data;
                    resultMerge.setData(new SlotInventory()
                    {
                        item = mainSlot.item,
                        quantity = 1,
                        category = mainSlot.category,
                        Empty = false,
                        dataExtend = new ItemInstance()
                        {
                            // rank = requireMerge[0].Data.dataExtend.Rank + 1,
                            levelItem = highestLevel
                        }
                    });
                }

                resultMerge.container.show();
            }
            else
            {
                resultMerge.container.close();
            }*/
        }

        public void Combine()
        {
            stateMachine.TriggerByLabel("combine_start");
            startAnimationMerge?.PlayFeedbacks();
            btnCombine.gameObject.Show(false);
            int countComplete = 0;
            var slotResult = resultMerge.Data;
            slotResult.dataExtend.IsEquip = IsEquip;
            // int levelHighest = requireMerge.Max(x => x.Data.dataExtend.Level);
            int levelHighest = mainMerge.Data.dataExtend.Level;
            slotResult.dataExtend.Level = levelHighest;
            var cacheResult = resultMerge.Data;
            // containerListWeapon.close();
            // tapToContinue.GetComponent<Button>().interactable = false;
            // tapToClose.GetComponent<Button>().interactable = false;
            var requireMat = _recipeController.TotalMaterial;
            var allMat = requireMerge.ToList();
            allMat.Add(mainMerge);
            foreach (var require in allMat)
            {
                require.AnimationMerge(resultMerge.transform, () =>
                {
                    countComplete++;
                    if (countComplete == requireMat)
                    {
                        stateMachine.TriggerByLabel("combine");
                        // tapToContinue.GetComponent<Button>().interactable = true;
                        // tapToClose.GetComponent<Button>().interactable = true;
                        // tapToContinue.show();
                        // tapToClose.close();
                        // slotSelect.Value.dataExtend.Rank = slotResult.dataExtend.Rank;
                        // slotSelect.Value.dataExtend.Level = slotResult.dataExtend.Level;
                        // slotSelect.Value.dataExtend.IsEquip = slotResult.dataExtend.IsEquip;
                        // slotSelect.Value.dataExtend.IsEquip = IsEquip;
                        GameDatabase.Instance.playerDataVariable.Value.Inventory.RemoveItem(mainMerge.Data, 1);
                        RemoveCache(mainMerge.Data);
                        foreach (var requireSub in requireMerge)
                        {
                            if (requireSub.Data.Empty) continue;
                            if (requireSub.Data.GetItem() is CharacterEquipmentItem)
                            {
                                RemoveCache(requireSub.Data);
                                GameDatabase.Instance.playerDataVariable.Value.inventory.RemoveItem(
                                    requireSub.Data,
                                    1);
                                if ((requireSub.Data.dataExtend as ItemInstance).Level > 1)
                                {
                                    SetupRefund(requireSub);
                                }
                            }
                            else
                            {
                                requireSub.Data.quantity += 1;
                                GameDatabase.Instance.playerDataVariable.Value.inventory.RemoveItem(
                                    requireSub.Data,
                                    1);
                            }
                        }

                        GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.COMBINE;
                        var slot = GameDatabase.instance.playerDataVariable.Value.inventory.AddItem(
                            slotResult.GetItem(), 1, slotResult.dataExtend);
                        if (IsEquipmentValid(slot))
                        {
                            AddCache(slot);
                        }
                        // FindObjectOfType<EquipmentItemDetailPanel>()?.SetData(slotSelect.Value);


                        mainMerge.setData(new SlotInventory()
                        {
                            Empty = true
                        });
                        mainMerge.gameObject.SetActive(false);
                        foreach (var requireSub in requireMerge)
                        {
                            requireSub.setData(new SlotInventory()
                            {
                                Empty = true
                            });
                            requireSub.transform.localScale = Vector3.one * 0.8f;
                            requireSub.gameObject.SetActive(false);
                        }


                        // OnDoneMerge();
                        // ShowResultPopup();
                        // var sequence = Sequence.Create();
                        // sequence.ChainDelay(1.5f).ChainCallback(() =>
                        // {
                        //
                        // })
                        //     .ChainDelay(0.5f).ChainCallback(() =>
                        //     {
                        // }).ChainDelay(0.3f).ChainCallback(ResetSelect);


                        // statPanel.show();

                        /*var characterEquipmentItem = resultMerge.Data.GetItem<CharacterEquipmentItem>();
                        var currentRank = Mathf.Max(characterEquipmentItem.rank, resultMerge.Data.GetRank());
                        if (characterEquipmentItem != null)
                        {
                            var rankConfig =
                                characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == currentRank) ??
                                characterEquipmentItem.rankBoosterConfig.Find(x => x.rank <= currentRank);
                            var rankPreviousConfig =
                                characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == currentRank - 1) ??
                                characterEquipmentItem.rankBoosterConfig.Find(x => x.rank <= currentRank - 1);
                            if (rankConfig != null && rankPreviousConfig != null)
                            {
                                var configList = rankConfig.boosters.ToList();
                                var previousConfigList = rankPreviousConfig.boosters.ToList();
                                /*var listBooster = new List<BoosterUpRankInfo>();
                                for (int i = 0; i < configList.Count; ++i)
                                {
                                    listBooster.Add(new BoosterUpRankInfo()
                                    {
                                        config = i < configList.Count ? configList[i] : default,
                                        previousConfig = i < previousConfigList.Count
                                            ? previousConfigList[i]
                                            : default,
                                        level = resultMerge.Data.dataExtend.Level
                                    });
                                }

                                boxDisplayBooster.DataSource = listBooster;#1#
                            }


                            /*if (rankConfig != null && rankPreviousConfig != null)
                            {
                                mainStat.setData(new BoosterUpRankInfo()
                                {
                                    config = rankConfig.mainBooster,
                                    previousConfig = rankPreviousConfig.mainBooster,
                                    level = resultMerge.Data.dataExtend.Level
                                });
                            }

                            mainStat.GetComponent<TweenPlayer>().restartAndDisable();
                            mainStat.GetComponent<TweenPlayer>().Play();#1#

                            MMEventManager.TriggerEvent(new CombineEquipEvent()
                            {
                                item = characterEquipmentItem.ID,
                                newRank = currentRank
                            });
                            if (btnAgain)
                            {
                                btnAgain.gameObject.SetActive(true);
                            }
                        }*/
                    }
                });
            }


            //  resultMerge.GetComponent<UIElement>().close(true);
        }

        private List<ItemAndQuantity> _refundMemory;

        private List<ItemAndQuantity> RefundMemory
        {
            get
            {
                if (_refundMemory == null)
                {
                    _refundMemory = new List<ItemAndQuantity>();
                }

                return _refundMemory;
            }
        }

        private void SetupRefund(SlotMergeItemUI requireSub)
        {
            var refund = GetRefundUpgrade(requireSub.Data);
            if (refund != null)
            {
                RefundMemory.AddRange(refund);
            }
        }

        public void ShowResultPopup()
        {
            var slotResult = resultMerge.Data;
            slotResult.Preview = false;
            slotResult.Empty = false;
            successResultMerge.setData(slotResult);
            successPanel.show();
        }


        public void OnDoneMerge()
        {
            resultMerge.GetComponent<CanvasGroup>().alpha = 1;
        }

        public void OnPopupSuccessClose()
        {
            if (_refundMemory != null && _refundMemory.Count > 0)
            {
                var lstReward = new List<IReward>();
                foreach (var itemAndQuantity in _refundMemory)
                {
                    lstReward.Add(new ItemInventoryReward()
                    {
                        item = itemAndQuantity.item,
                        amount = itemAndQuantity.amount
                    });
                }

                eventCommandShowRefund.Raise(new PopupInfoRewards()
                {
                    rewards = lstReward
                });
                _refundMemory.Clear();
            }
        }

        public bool IsEnable(SlotInventory data)
        {
            if (_recipeController == null) return true;
            if (_recipeController.IsMaterialMerge(data))
            {
                if (data.GetItem() is EquipmentBlueprintItem && data.quantity > 0)
                {
                    return true;
                }

                if (!IsSelected(data))
                {
                    return true;
                }

                return false;
            }

            return false;
        }

        public bool IsSelected(SlotInventory data)
        {
            foreach (var mat in requireMerge)
            {
                if (mat.Data == data) return true;
            }

            return false;
        }

        public bool IsHighlight(SlotInventory data)
        {
            if (_recipeController == null) return false;
            return _recipeController.IsMaterialMerge(data);
        }

        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostConfigVariable;
        public PopupInfoRewardsGameEvent eventCommandShowRefund;

        private List<ItemAndQuantity> GetRefundUpgrade(SlotInventory slotInventory)
        {
            return upgradeCostConfigVariable.GetListPriceFromAndToLevel(
                slotInventory.GetItem() as CharacterEquipmentItem, 1, (slotInventory.dataExtend as ItemInstance).Level);
        }


        public SlotMergeItemUI fxSlotUI;
        public float animFlyTime = 0.3f;

        public void MoveSlotToPos(SlotInventory data, Transform from, Transform to, Action onComplete)
        {
            MMEventManager.TriggerEvent(new BlockInputData() { show = true });
            fxSlotUI.setData(data);

            var rectTransform = fxSlotUI.GetComponent<RectTransform>();
            // Destroy(icon.GetComponent<AspectRatioFitter>());
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

            var rectTarget = to.GetComponent<RectTransform>().rect;
            var rectFrom = from.GetComponent<RectTransform>().rect;
            rectTransform.sizeDelta = new Vector2(rectFrom.width, rectFrom.height);

            rectTransform.anchoredPosition = WorldToCanvasPosition(from.transform.position,
                fxSlotUI.transform.parent.GetComponent<RectTransform>());
            fxSlotUI.gameObject.SetActive(true);

            var target = WorldToCanvasPosition(to.transform.position,
                fxSlotUI.transform.parent.GetComponent<RectTransform>());

            rectTransform.DOSizeDelta(rectTarget.size, animFlyTime).SetUpdate(true);
            rectTransform.DOAnchorPos(target, animFlyTime).SetUpdate(true)
                .OnComplete(() =>
                {
                    MMEventManager.TriggerEvent(new BlockInputData() { show = false });
                    fxSlotUI.gameObject.SetActive(false);
                    onComplete?.Invoke();
                });
        }


        protected Vector2 WorldToCanvasPosition(Vector3 worldPosition, RectTransform transformRoot)
        {
            Vector2 viewportPosition = Camera.main.WorldToViewportPoint(worldPosition);
            return ViewPortPointToCanvasPos(viewportPosition, transformRoot);
            // Vector2 canvasSize = canvasRectTransform.sizeDelta;
            Vector2 canvasSize = new Vector2(transformRoot.rect.width, transformRoot.rect.height);
            // return viewportPosition;
            return new Vector2((viewportPosition.x - 0.5f) * canvasSize.x, (viewportPosition.y - 0.5f) * canvasSize.y);
        }

        private Vector2 ViewPortPointToCanvasPos(Vector3 viewportPosition, RectTransform transformRoot)
        {
            Vector2 canvasSize = new Vector2(transformRoot.rect.width, transformRoot.rect.height);
            // return viewportPosition;
            return new Vector2((viewportPosition.x - 0.5f) * canvasSize.x, (viewportPosition.y - 0.5f) * canvasSize.y);
        }
    }
}