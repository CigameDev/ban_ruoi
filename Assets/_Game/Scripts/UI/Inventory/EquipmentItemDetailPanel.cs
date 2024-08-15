using System;
using System.Collections.Generic;
using EazyEngine.Core;
using EazyEngine.UI;
using Ilumisoft.VisualStateMachine;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using PrimeTween;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public interface IEquipmentSlot
    {
        SlotInventory SlotInventory { get; }
        void SetData(SlotInventory data);
        void Action();
    }

    public class EquipmentItemDetailPanel : BaseItemDetailPanel
    {
        public Button btnEquipment;
        public Button[] btnUpgrade;
        public Button btnReset;
        public DisplayBoosterBox boxDisplayBooster;
        public ItemDisplayBoosterUI mainStat;
        public PriceItemUI[] priceInfoUI;
        public ImageSpritePicker[] rankGraphic;
        public TMP_Text[] txtColorRank;
        public TMP_Text textRankItem, descriptionEquip;
        public GameEvent showCombine;
        public SlotInventoryVariable slotSelect;
        public Button closeBtn; //for tutorial
        public StateMachine stateMachine;
        public SlicedFilledImage fillLevel;
        protected IEquipmentSlot slotEmpty;
        public MMF_Player equipPlayerFb;
        public MMF_Player unEquipPlayerFb;
        public MMF_Player switchEquipPlayerFb;
        public MMF_Player levelUpFb;
        public MMF_Player levelMaxFb;
        public EquipmentUIShow equipmentUIShow;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostConfigVariable;
        public EquipmentUpgradeConfigVariable upgradeByRarityInfo;
        public EazyGroupTabNGUI gradeTabController;
        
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

        private void OnDisable()
        {
            if (Data != null)
            {
                Data.OnItemValueChanged -= RefreshData;
                Data = null;
            }
        }


        public override void SetData(SlotInventory slot)
        {
            base.SetData(slot);

            Data = slot;

            SetDownGradeGroupButtonState();

            var categorySlot = (slot.GetItem() as CharacterEquipmentItem).characterEquipmentSlot.ID.ToString();

            slotEmpty = EquipmentSlot.equipmentSlot.Find(x =>
                x.SlotInventory == null && x.categoryItem.ID == categorySlot);
            if (slotEmpty == null)
            {
                slotEmpty = EquipmentSlot.equipmentSlot.Find(x => x.categoryItem.ID == categorySlot);
            }

            var itemData = (slot.dataExtend as ItemInstance);
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
                equipmentItem = slot.GetItem() as CharacterEquipmentItem,
                level = itemData?.Level ?? 0,
                mode = EquipmentInfoShowMode.Inventory,
                isEquip = itemData?.IsEquip ?? false,
                rarity = itemData?.ItemRarity,
                empty = slot.Empty,
            });


            // btnEquipment.interactable = slot.dataExtend.Level > 0;
            // var textEquip = btnEquipment.GetComponentInChildren<TMP_Text>(true);
            // var textEquipTranslate = "Equip";
            // var textUnEquipTranslate = "UnEquip";
            // textEquip.text = ((ItemInstance)slot.dataExtend).isEquip ? textUnEquipTranslate : textEquipTranslate;


            stateMachine.ForceEnterState((itemData?.IsEquip ?? false) ? "equipped" : "no_equip");


            var limitLevel = GetLimitLevel();
            var currentLevel = GetCurrentLevel();
            var maxPotentialLevel = GetMaxLevelPotential();
            var currentRank = (slot.dataExtend as ItemInstance).ItemRarity.itemRarityTier.level;
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            bool isCanUpgrade = true;
            if (characterEquipmentItem != null)
            {
                foreach (var rank in rankGraphic)
                {
                    rank.setFrameIndex(currentRank - 1);
                }

                foreach (var txt in txtColorRank)
                {
                    txt.color = (slot.dataExtend as ItemInstance).ItemRarity.Color;
                    txt.text = (slot.dataExtend as ItemInstance).ItemRarity.Name;
                }


                // textRankItem.text = SurvivalUtility.GetString(currentRank);
                // textRankItem.color = SurvivalUtility.GetColor(currentRank);

                //todo: show stat modified
                /*var maxConfig = characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == 4);
                var boosters = new List<BoosterConfig>();
                for (int i = 1; i < characterEquipmentItem.rankBoosterConfig.Length; ++i)
                {
                    if (currentRank > i)
                    {
                        boosters.Add(characterEquipmentItem.rankBoosterConfig[currentRank].boosters[i - 1]);
                    }
                    else
                    {
                        boosters.Add(characterEquipmentItem.rankBoosterConfig[i].boosters[i - 1]);
                    }
                }

                if (maxConfig != null)
                    boxDisplayBooster.ShowData(boosters, slot);*/

                int countPrice = 0;

                var priceInfos = upgradeCostConfigVariable.GetListPrice(characterEquipmentItem, currentLevel);
                for (int j = 0; j < priceInfoUI.Length; j++)
                {
                    var priceUI = priceInfoUI[j];
                    priceUI.gameObject.SetActive(priceInfos.Count > j);
                    if (priceInfos.Count > j)
                    {
                        var priceInfo1 = new PriceInfo()
                        {
                            item = priceInfos[j].item,
                            quantity = priceInfos[j].amount,
                        };

                        /*var priceInfo1 = rankConfig.priceUpLevelProgress[0]
                            .GetDisplayItemInfoAtLevel(slot.dataExtend.Level);*/
                        priceInfo1.existItem =
                            GameDatabase.Instance.playerDataVariable.Value.inventory.GetQuantity(priceInfo1.item.ID,
                                priceInfo1.item.category);
                        isCanUpgrade = isCanUpgrade && priceInfo1.existItem >= priceInfos[j].amount;
                        priceUI.setData(priceInfo1);
                    }
                }

                /*if (rankConfig != null)
                {
                    mainStat.setData(new BoosterInfo()
                    {
                        config = rankConfig.mainBooster,
                        level = slot.dataExtend.Level
                    });
                    mainStat.GetComponentInChildren<TypewriterCore>().ShowText(mainStat.descriptionText.text);
                    mainStat.GetComponentInChildren<TypewriterCore>().StartShowingText();
                    mainStat.GetComponentInChildren<TypewriterCore>().SkipTypewriter();


                }*/
                UpdateStat();
                SetUpgradeRarityUI();
            }


            foreach (var btn in btnUpgrade)
            {
                btn.interactable = isCanUpgrade && currentLevel < limitLevel;
            }

            var canEqmDownGrade = CanEquipmentDownGrade();
            btnReset.interactable = currentLevel > 1 || canEqmDownGrade;

            stateMachine?.ForceEnterState("normal");
            if (currentLevel >= limitLevel)
            {
                if (currentLevel >= maxPotentialLevel)
                {
                    stateMachine?.ForceEnterState("maxLevel");
                }
                else
                {
                    stateMachine?.ForceEnterState("limit");
                }
            }

            if (fillLevel != null)
            {
                fillLevel.fillAmount = (float)currentLevel / (float)limitLevel;
            }

            descriptionEquip.text = characterEquipmentItem.Description;
        }
        
        private void RefreshData()
        {
            SetData(Data);
        }

        private int GetCurrentLevel()
        {
            return Mathf.Min(GetLimitLevel(), MainSlot.dataExtend.Level);
        }

        private int GetMaxLevelPotential()
        {
            var itemInfo = (MainSlot.dataExtend as ItemInstance);
            var dataStats =
                upgradeByRarityInfo.Value.FindMaxStatsData(BaseItem as CharacterEquipmentItem, itemInfo.ItemRarity);
            return dataStats.maxLevel;
        }

        private int GetLimitLevel()
        {
            var itemInfo = (MainSlot.dataExtend as ItemInstance);
            var dataStats = upgradeByRarityInfo.Value.FindStatsData(BaseItem as CharacterEquipmentItem
                , itemInfo.ItemRarity);
            return dataStats.maxLevel;
        }

        public bool CanEquipmentDownGrade()
        {
            return MainSlot.dataExtend is ItemInstance itemInfo
                   && itemInfo.ItemRarity.CanGradeDown();
        }

        private void SetDownGradeGroupButtonState()
        {
            if (!gradeTabController)
            {
                return;
            }

            //Default level down tab state is always true
            var states = new bool[2];
            states[0] = true;
            states[1] = CanEquipmentDownGrade();
            if (!states[1])
            {
                gradeTabController.ResetToDefaultTab();
            }

            gradeTabController.SetButtonTabStatus(states);
        }


        private bool IsMaxLevel()
        {
            return GetLimitLevel() <= MainSlot.dataExtend.Level;
        }


        public void QuickUpgrade()
        {
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            if (characterEquipmentItem != null)
            {
                var currentLevel = GetCurrentLevel();

                var maxLevel = GetMaxLevelPotential();

                int levelUpgradeMax =
                    upgradeCostConfigVariable.GetMaxLevelCanUpgrade(characterEquipmentItem, currentLevel, maxLevel);
                BaseInventoryPanel.skipReload = true;
                GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.EQUIPMENT_QUICK_UPGRADE;
                for (int i = currentLevel; i <= levelUpgradeMax; i++)
                {
                    var requiredItems = upgradeCostConfigVariable.GetListPrice(characterEquipmentItem, i);
                    DoUpgrade(requiredItems, true);
                }

                BaseInventoryPanel.skipReload = false;
                MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                {
                    inventory = MainSlot.MainInventory,
                    currentSlot = MainSlot,
                    behaviorType = BehaviorType.Reload
                });
                GameDatabase.Instance.playerDataVariable.ForceRaise();
                if (levelMaxFb) levelMaxFb.PlayFeedbacks();
            }
        }

        private void DoUpgrade(List<ItemAndQuantity> requiredItems, bool multi = false)
        {
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            foreach (var price in requiredItems)
            {
                var amount = price.amount;
                GameDatabase.Instance.playerDataVariable.Value.inventory.AddItem(price.item,
                    (int)-amount);
            }

            MainSlot.dataExtend.Level++;
            SetData(MainSlot);

            MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
            {
                inventory = MainSlot.MainInventory,
                currentSlot = MainSlot
            });
            MMEventManager.TriggerEvent(new UpgradeEquipEvent()
            {
                item = characterEquipmentItem,
                newLevel = MainSlot.dataExtend.Level
            });

            if (!multi)
            {
                GameDatabase.Instance.playerDataVariable.ForceRaise();
                if (levelUpFb) levelUpFb.PlayFeedbacks();
            }
        }

        public void Upgrade()
        {
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            if (characterEquipmentItem != null)
            {
                var currentLevel = GetCurrentLevel();

                GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.EQUIPMENT_UPGRADE;
                DoUpgrade(upgradeCostConfigVariable.GetListPrice(characterEquipmentItem, currentLevel));
                /*foreach (var price in upgradeCostConfigVariable.GetListPrice(characterEquipmentItem, currentLevel))
                {
                    var amount = price.amount;
                    GameDatabase.Instance.playerDataVariable.Value.inventory.AddItem(price.item,
                        (int)-amount);
                }
                MainSlot.dataExtend.Level++;
                SetData(MainSlot);

                MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                {
                    inventory = MainSlot.MainInventory,
                    currentSlot = MainSlot
                });
                MMEventManager.TriggerEvent(new UpgradeEquipEvent()
                {
                    item = characterEquipmentItem,
                    newLevel = MainSlot.dataExtend.Level
                });

                GameDatabase.Instance.playerDataVariable.ForceRaise();
                playerUpgrade?.PlayFeedbacks();*/
            }
        }

        public void Equip()
        {
            var eventData = new EquipEquipmentEvent();
            eventData.mainEquip = (CharacterEquipmentItem)MainSlot.GetItem();
            if (slotEmpty.SlotInventory == MainSlot)
            {
                //unequip
                MainSlot.dataExtend.IsEquip = false;
                MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                {
                    inventory = MainSlot.MainInventory,
                    currentSlot = MainSlot,
                    behaviorType = BehaviorType.UnEquip
                });
                unEquipPlayerFb?.PlayFeedbacks();
                eventData.isEquip = false;
            }
            else
            {
                eventData.isEquip = true;
                if (slotEmpty.SlotInventory == null)
                {
                    //equip empty slot
                    MainSlot.dataExtend.IsEquip = true;

                    slotEmpty.SetData(MainSlot);
                    slotEmpty.Action();
                    MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                    {
                        inventory = MainSlot.MainInventory,
                        currentSlot = MainSlot,
                        behaviorType = BehaviorType.Equip
                    });
                    equipPlayerFb?.PlayFeedbacks();
                }
                else
                {
                    //switch equipment
                    eventData.removeEquip = (CharacterEquipmentItem)slotEmpty.SlotInventory.GetItem();
                    slotEmpty.SlotInventory.dataExtend.IsEquip = false;
                    MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                    {
                        inventory = MainSlot.MainInventory,
                        currentSlot = slotEmpty.SlotInventory,
                        behaviorType = BehaviorType.UnEquip
                    });
                    MainSlot.dataExtend.IsEquip = true;

                    slotEmpty.SetData(MainSlot);
                    slotEmpty.Action();
                    MMEventManager.TriggerEvent(new BehaviorInventoryEvent()
                    {
                        inventory = MainSlot.MainInventory,
                        currentSlot = MainSlot,
                        behaviorType = BehaviorType.Equip
                    });
                    switchEquipPlayerFb?.PlayFeedbacks();
                }
            }


            MMEventManager.TriggerEvent(eventData);

            GetComponent<UIElement>().close();
            //   GameManager.Instance.SaveMainData();
        }

        protected bool enableState = false;
        private float finalValue;
        private float tempValue;
        public TMP_Text statText;
        public Image statIcon;
        public PlaneDataVariable planeDataVariable;
        public Button arrowAnim;
        protected Tween tweenStat;
        public StatsInfoConfigVariable statsInfoConfigVariable;


        private void OnEnable()
        {
            enableState = true;
        }

        [Button]
        public void UpdateStat()
        {
            if (enableState)
            {
                var mod = planeDataVariable.CalculateEquipmentStat(MainSlot.GetItem() as CharacterEquipmentItem,
                    MainSlot.dataExtend as ItemInstance, false);
                finalValue = mod?.Value ?? 0f;
                tempValue = finalValue;
                statText.text = StringUtils.convertMoneyAndAddText((long)finalValue);
                arrowAnim.gameObject.SetActive(false);
                statIcon.sprite = statsInfoConfigVariable.GetSpriteStat(mod);
            }
            else
            {
                tempValue = planeDataVariable.CalculateEquipmentStat(MainSlot.GetItem() as CharacterEquipmentItem,
                    MainSlot.dataExtend as ItemInstance, false)?.Value ?? 0f;
            }
        }

        private void SetUpgradeRarityUI()
        {
            var statModifier = planeDataVariable.CalculateEquipmentStat(MainSlot.GetItem() as CharacterEquipmentItem,
                MainSlot.dataExtend as ItemInstance, false);

            var listStat = planeDataVariable.GetEquipmentAllStatsData(MainSlot.GetItem() as CharacterEquipmentItem);

            boxDisplayBooster.ShowData(listStat, statModifier.statType,MainSlot);
        }


        private void LateUpdate()
        {
            if (enableState)
            {
                enableState = false;
            }

            if (Math.Abs(finalValue - tempValue) > float.Epsilon)
            {
                arrowAnim.interactable = finalValue < tempValue;

                if (tweenStat.duration != 0)
                {
                    tweenStat.Stop();
                }

                tweenStat = Tween.Custom((float)finalValue, (float)tempValue, duration: 1,
                        onValueChange: newVal => statText.text = StringUtils.convertMoneyAndAddText((long)newVal))
                    .OnComplete(
                        () =>
                        {
                            arrowAnim.gameObject.SetActive(false);
                            tweenStat = default;
                        });

                arrowAnim.gameObject.SetActive(true);
            }


            finalValue = tempValue;
        }

        public void Combine()
        {
            slotSelect.Value = MainSlot;
            showCombine.Raise();
        }
    }

    #region mm event

    [System.Serializable]
    public class UpgradeEquipEvent
    {
        public int newLevel;
        public CharacterEquipmentItem item;
    }

    [System.Serializable]
    public class EquipEquipmentEvent
    {
        public bool isEquip;
        public CharacterEquipmentItem removeEquip;
        public CharacterEquipmentItem mainEquip;
    }

    #endregion
}