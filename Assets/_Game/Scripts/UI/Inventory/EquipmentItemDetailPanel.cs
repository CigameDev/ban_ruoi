using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using EazyEngine.Core;
using EazyEngine.UI;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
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
        public Button btnEquipment, btnUpgrade;
        public DisplayBoosterBox boxDisplayBooster;
        public ItemDisplayBoosterUI mainStat;
        public PriceItemUI price1, price2;
        public ImageSpritePicker[] rankGraphic;
        public TMP_Text textRankItem, descriptionEquip;
        public GameEvent showCombine;
        public SlotInventoryVariable slotSelect;
        public MMF_Player playerUpgrade;
        public Button closeBtn; //for tutorial
        public GameObject limitLevelLayer;
        public SlicedFilledImage fillLevel;
        protected IEquipmentSlot slotEmpty;
        public MMF_Player equipPlayerFb;
        public MMF_Player unEquipPlayerFb;
        public MMF_Player switchEquipPlayerFb;
        public CharacterEquipmentUpgradeCostConfigVariable upgradeCostConfigVariable;
        public EquipmentUpgradeConfigVariable upgradeByRarityInfo;

        protected string cacheLevelFormat;

        private void Awake()
        {
            cacheLevelFormat = levelText.text;
        }

        public override void SetData(SlotInventory slot)
        {
            base.SetData(slot);
            var categorySlot = (slot.GetItem() as CharacterEquipmentItem).category.ID.ToString();

            slotEmpty = EquipmentSlot.equipmentSlot.Find(x =>
                x.SlotInventory == null && x.categoryItem.ID == categorySlot);
            if (slotEmpty == null)
            {
                slotEmpty = EquipmentSlot.equipmentSlot.Find(x => x.categoryItem.ID == categorySlot);
            }


            btnEquipment.interactable = slot.dataExtend.Level > 0;
            var textEquip = btnEquipment.GetComponentInChildren<TMP_Text>(true);
            var textEquipTranslate = "Equip";
            var textUnEquipTranslate = "UnEquip";
            textEquip.text = ((ItemInstance)slot.dataExtend).isEquip ? textUnEquipTranslate : textEquipTranslate;
            
            
            
            var limitLevel = GetLimitLevel();
            var currentLevel = GetCurrentLevel();
            var currentRank = (slot.dataExtend as ItemInstance).ItemRarity.itemRarityTier.level;
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            if (characterEquipmentItem != null)
            {
                
                foreach (var rank in rankGraphic)
                {
                    rank.setFrameIndex(currentRank - 1);
                }
                
                var rankConfig = characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == currentRank) ??
                                 characterEquipmentItem.rankBoosterConfig.Find(x => x.rank <= currentRank);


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
                foreach (var price in upgradeCostConfigVariable.GetListPrice(characterEquipmentItem,currentRank))
                {
                    countPrice++;
                    price1.gameObject.SetActive(countPrice > 0);
                    price2.gameObject.SetActive(countPrice > 1);
                    var amount = price.amount;
                    GameDatabase.Instance.playerDataVariable.Value.inventory.AddItem(price.item,
                        (int)-amount);
                    
                    if (price1.gameObject.activeSelf)
                    {
                        var priceInfo1 = new PriceInfo()
                        {
                            item = price.item,
                            quantity = amount,
                        };
                        /*var priceInfo1 = rankConfig.priceUpLevelProgress[0]
                            .GetDisplayItemInfoAtLevel(slot.dataExtend.Level);*/
                        priceInfo1.existItem =
                            GameDatabase.Instance.playerDataVariable.Value.inventory.GetQuantity(price.item.ID,
                                priceInfo1.item.category);
                        price1.setData(priceInfo1);
                    }

                    if (price2.gameObject.activeSelf)
                    {
                        var priceInfo2 = new PriceInfo()
                        {
                            item = price.item,
                            quantity = amount,
                        };
                        /*var priceInfo1 = rankConfig.priceUpLevelProgress[0]
                            .GetDisplayItemInfoAtLevel(slot.dataExtend.Level);*/
                        priceInfo2.existItem =
                            GameDatabase.Instance.playerDataVariable.Value.inventory.GetQuantity(price.item.ID,
                                priceInfo2.item.category);
                        price2.setData(priceInfo2);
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
            }

            if (!price1.gameObject.activeSelf)
            {
                btnUpgrade.interactable = false;
                return;
            }

            btnUpgrade.interactable = price1.Data.existItem >= price1.Data.quantity &&
                                      (!price2.gameObject.activeSelf ||
                                       price2.Data.existItem >= price2.Data.quantity) && currentLevel < limitLevel;
            limitLevelLayer.gameObject.SetActive(currentLevel >= limitLevel);
            levelText.text = string.Format(cacheLevelFormat, currentLevel, limitLevel);
            if (fillLevel != null)
            {
                fillLevel.fillAmount = (float)currentLevel / (float)limitLevel;
            }
            descriptionEquip.text = characterEquipmentItem.Description;
        }

        private int GetCurrentLevel()
        {
            return Mathf.Min(GetLimitLevel(), MainSlot.dataExtend.Level);
        }
        
        private int GetLimitLevel()
        {
            var itemInfo = (MainSlot.dataExtend as ItemInstance);
            var dataStats = upgradeByRarityInfo.Value.FindStatsData(BaseItem as CharacterEquipmentItem
                , itemInfo.ItemRarity);
            return dataStats.maxLevel;
        }
        private bool IsMaxLevel()
        {
            return GetLimitLevel() <= MainSlot.dataExtend.Level;
        }
        public void Upgrade()
        {
            var characterEquipmentItem = BaseItem as CharacterEquipmentItem;
            if (characterEquipmentItem != null)
            {
                var currentRank = GetCurrentLevel();
                
                
                foreach (var price in upgradeCostConfigVariable.GetListPrice(characterEquipmentItem,currentRank))
                {
                    var amount = price.amount;
                    GameDatabase.Instance.playerDataVariable.Value.inventory.AddItem(price.item,
                        (int)-amount);
                }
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
            playerUpgrade?.PlayFeedbacks();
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