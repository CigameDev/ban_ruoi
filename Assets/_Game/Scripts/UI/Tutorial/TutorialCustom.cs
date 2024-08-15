using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using MEC;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using LogicUtils = LoogLib.Utils.LogicUtils;
using Random = UnityEngine.Random;

namespace SpaceShip.UI
{
    public class TutorialCustom
    {
    }

    [Serializable]
    public class WaitEventRaise : BaseTutStep
    {
        public GameEvent eventWait;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            eventWait.AddListener(OnEventRaise);
        }

        private void OnEventRaise()
        {
            eventWait.RemoveListener(OnEventRaise);
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    #region talent

    [System.Serializable]
    public class ShowHandAtTalent : BaseTutStep
    {
        public GameObjectVariable talentMapAddress;
        private Transform _targetTalent;
        private TalentTreePanel _talentMap;
        public string contentFloatDialog;
        public BaseItem pointItem;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);

            TutorialManager.ShowBlockInput();

            if (LogicUtils.IsScriptAddressNull(talentMapAddress))
            {
                talentMapAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            talentMapAddress.RemoveListener(OnValueChanged);
            if (_talentMap != null)
            {
                _talentMap.OnDrawDone -= ShowTut;
            }
        }

        private void OnValueChanged()
        {
            talentMapAddress.RemoveListener(OnValueChanged);
            _talentMap = talentMapAddress.Value.GetComponentInChildren<TalentTreePanel>();
            if (_talentMap.IsDrawDone)
            {
                ShowTut();
            }
            else
            {
                _talentMap.OnDrawDone += ShowTut;
            }
        }

        private void ShowTut()
        {
            _talentMap.OnDrawDone -= ShowTut;
            TutorialManager.HideBlockInput();
            var lockedTalent = _talentMap.allTalentItems.LastOrDefault(x => x.talentStatus == TalentStatus.Unlocked);
            var inv = GameDatabase.Instance.playerDataVariable.Value.Inventory;
            
            GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.TUTORIAL_UPGRADE;
            inv.AddItem(GameDatabase.Instance.goldItem, lockedTalent.costGold);
            inv.AddItem(pointItem, lockedTalent.costPoint);
            _targetTalent = lockedTalent.leafButton.transform;
            TutorialManager.MakeHighlightElement(_targetTalent.gameObject);
            if (!string.IsNullOrWhiteSpace(contentFloatDialog))
            {
                Timing.CallDelayed(0.1f,
                    () => { TutorialManager.floatPopupCtrl.ShowData(contentFloatDialog, _targetTalent); });
            }

            TutorialManager.ShowHandAtTarget(_targetTalent.gameObject, () => { OnPress(); });
        }

        private void OnPress()
        {
            _targetTalent.GetComponent<Button>().onClick.Invoke();
            TutorialManager.ResetAllHighlightElement();
            TutorialManager.floatPopupCtrl.Hide();
            EndTut();
        }
    }

    #endregion

    #region shop

    [System.Serializable]
    public class ShowHandAtBigChestPack : BaseTutStep
        , IPackageExtract
    {
        public GameObjectVariable shopAddress;
        public GameObjectVariable packAddress;
        public GameObjectVariable packBuyBtnAddress;
        private ShopBox _shop;
        private Button targetBtn;
        public float delay = 0.1f;
        public BaseItem itemRequired;
        public float timePreventBlock = 10f;
        private Coroutine _corouPreventBlock;
        private int step;
        public List<CharacterEquipmentSlot> slotTypeAllow;
        public List<ItemTier> itemTierAllow;
        public List<ItemRarity> rarityAllow;
        public string messageFloatPopup;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            TutorialManager.ShowBlockInput();
            CheckInventory();
            // ModifyCharacterEquipmentItem.modifyGachaRateTemp = this;
            step = 0;
            if (timePreventBlock > 0)
            {
                _corouPreventBlock = TutorialManager.StartCoroutine(StartPreventBlock());
            }

            if (LogicUtils.IsScriptAddressNull(shopAddress) || LogicUtils.IsScriptAddressNull(packAddress))
            {
                shopAddress.AddListener(OnValueChanged);
                packAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        private void CheckInventory()
        {
            var inventory = GameDatabase.Instance.playerDataVariable.Value.Inventory.AddItem(itemRequired, 0);
            if (inventory == null || inventory.quantity == 0)
            {
                GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.TUTORIAL_BIG_CHEST;
                GameDatabase.Instance.playerDataVariable.Value.Inventory.AddItem(itemRequired, 1);
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        private IEnumerator StartPreventBlock()
        {
            yield return new WaitForSecondsRealtime(timePreventBlock);
            if (step < 3)
            {
                Debug.Log("Force Stop tutorial 1");
                Stop();
                _tutorial.EndTut();
            }

            if (step == 3)
            {
                Debug.Log("Force Stop tutorial 2");
                OnPress();
            }
        }

        public override void Stop()
        {
            shopAddress.RemoveListener(OnValueChanged);
            packAddress.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged()
        {
            if (LogicUtils.IsScriptAddressNull(shopAddress) || LogicUtils.IsScriptAddressNull(packAddress)) return;
            shopAddress.RemoveListener(OnValueChanged);
            packAddress.RemoveListener(OnValueChanged);
            step = 1;
            Timing.CallDelayed(delay, Segment.RealtimeUpdate, () =>
            {
                step = 2;
                TutorialManager.HideBlockInput();
                _shop = shopAddress.Value.GetComponentInChildren<ShopBox>();
                _shop.targetElement = packAddress.Value.transform;
                _shop.ScrollTo(0f);
                targetBtn = packBuyBtnAddress.Value.GetComponentInChildren<Button>();
                if (!string.IsNullOrWhiteSpace(messageFloatPopup))
                {
                    TutorialManager.floatPopupCtrl.ShowData(messageFloatPopup, targetBtn.transform);
                }
 
                TutorialManager.MakeHighlightElement(targetBtn.gameObject);
                TutorialManager.ShowHandAtTarget(targetBtn.gameObject, () => { OnPress(); });
                step = 3;
            });
        }

        private void OnPress()
        {
            if (_corouPreventBlock != null)
            {
                TutorialManager.StopCoroutine(_corouPreventBlock);
            }

            TutorialManager.ResetAllHighlightElement();
            TutorialManager.floatPopupCtrl.Hide();
            step = 4;
            ItemPackage.alterExtract = this;
            targetBtn.onClick.Invoke();
            ItemPackage.alterExtract = null;
            EndTut();
        }


        public ItemTreasureInfo[] Extract()
        {
            var pool = GameDatabase.Instance.GetItems<CharacterEquipmentItem>().Where(x =>
                (slotTypeAllow.Count == 0 || slotTypeAllow.Contains(x.characterEquipmentSlot))
                && (itemTierAllow.Count == 0 || itemTierAllow.Contains(x.equipmentSet.itemTier))
            ).ToList();

            return new ItemTreasureInfo[]
            {
                new ItemTreasureInfo()
                {
                    item = pool[Random.Range(0, pool.Count)],
                    quantity = 1,
                    rarityID = rarityAllow[Random.Range(0, rarityAllow.Count)].ID
                }
            };
        }
    }

    [System.Serializable]
    public class WaitAllPopupCloseClose : BaseTutStep
    {
        public GameObjectCollection popupCollection;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            Debug.Log("WaitAllPopupCloseClose Play");
            if (popupCollection.Count == 0)
            {
                Debug.Log("WaitAllPopupCloseClose End Immediate");
                EndTut();
            }
            else
            {
                popupCollection.onRemoveElement += CheckForEndTut;
            }
        }


        private void CheckForEndTut(GameObject obj)
        {
            CheckForEndTut();
        }

        private void CheckForEndTut()
        {
            Debug.Log($"WaitAllPopupCloseClose OnCheck {popupCollection.Count}");
            if (popupCollection.Count == 0)
            {
                Debug.Log("WaitAllPopupCloseClose End 2");
                popupCollection.onRemoveElement -= CheckForEndTut;
                EndTut();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            popupCollection.onRemoveElement -= CheckForEndTut;
        }
    }


    [System.Serializable]
    public class ConditionLoadingSceneClose : BaseTutStep
    {
        public IntVariable loadingVariable;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            if (loadingVariable == 0)
            {
                Debug.Log("Loading Scene Not Open End Immediate");
                EndTut();
            }
            else
            {
                loadingVariable.AddListener(WaitLoadingSceneClose);
            }
        }

        private void WaitLoadingSceneClose()
        {
            if (loadingVariable == 0)
            {
                loadingVariable.RemoveListener(WaitLoadingSceneClose);
                EndTut();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            loadingVariable.RemoveListener(WaitLoadingSceneClose);
        }
    }

    #endregion

    #region inventory

    [System.Serializable]
    public class ShowHandAtWeaponSlot : BaseTutStep
    {
        public GameObjectVariable inventoryPanelAddress;
        private InventoryPanel _inventoryPanel;
        public CharacterEquipmentSlot targetSlotType;
        private Transform _equipSlot;
        public float delayOpenInvPanel = 0.5f;
        public string message;
        public Vector2 offset;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);

            TutorialManager.ShowBlockInput();
            if (LogicUtils.IsScriptAddressNull(inventoryPanelAddress))
            {
                inventoryPanelAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            inventoryPanelAddress.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged()
        {
            inventoryPanelAddress.RemoveListener(OnValueChanged);
            Timing.CallDelayed(delayOpenInvPanel, Segment.RealtimeUpdate, () =>
            {
                TutorialManager.HideBlockInput();
                _inventoryPanel = inventoryPanelAddress.Value
                    .GetComponentInChildren<InventoryPanel>();
                _equipSlot =
                    EquipmentSlot.equipmentSlot.FirstOrDefault(x => x.categoryItem == targetSlotType && (!x.SlotInventory?.Empty ?? false ))?.transform;
                if (_equipSlot == null)
                {
                    _equipSlot = _inventoryPanel.Items.FirstOrDefault(x =>
                        x is InventorySlotUI slot
                        && slot.Data.GetItem() is CharacterEquipmentItem equip
                        && equip.characterEquipmentSlot == targetSlotType
                    )?.transform;
                }

                // var slotRectTransform = _equipSlot.GetComponent<RectTransform>();
                // var targetHandPos = slotRectTransform.TransformPoint(slotRectTransform.rect.center);
                if (!string.IsNullOrWhiteSpace(message))
                {
                    TutorialManager.floatPopupCtrl.ShowData(message, _equipSlot.transform, offset);
                }

                TutorialManager.MakeHighlightElement(_equipSlot.gameObject);
                TutorialManager.ShowHandAtTarget(_equipSlot.gameObject, () => { OnPress(); });
            });
        }


        private void OnPress()
        {
            TutorialManager.floatPopupCtrl.Hide();
            TutorialManager.ResetAllHighlightElement();
            if (_equipSlot.TryGetComponent<EquipmentSlot>(out var slot))
            {
                slot.Select();
            }
            else if (_equipSlot.TryGetComponent<InventorySlotUI>(out var invSlot))
            {
                invSlot.SelectItem();
            }

            EndTut();
        }
    }

    [System.Serializable]
    public class FindBtnUpgradeWeapon : IFindButton
    {
        public GameObjectVariable rootAddress;

        public Button Find(GameObject goRoot)
        {
            var equipDetailPnl = goRoot.transform.GetComponentInChildren<EquipmentItemDetailPanel>();
            return equipDetailPnl.btnUpgrade[0];
        }

        public GameObject Find()
        {
            return Find(rootAddress.Value).gameObject;
        }
    }

    [System.Serializable]
    public class FindBtnCloseItemDetailPnl : IFindButton
    {
        public GameObjectVariable rootAddress;

        public Button Find(GameObject goRoot)
        {
            var equipDetailPnl = goRoot.transform.GetComponentInChildren<EquipmentItemDetailPanel>();
            return equipDetailPnl.closeBtn;
        }

        public GameObject Find()
        {
            return Find(rootAddress.Value).gameObject;
        }
    }

    [System.Serializable]
    public class EnableReviveFeature : BaseTutStep
    {
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            GameDatabase.Instance.playerDataVariable.Value.allowRevive = true;
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
            GameDatabase.Instance.playerDataVariable.Value.allowRevive = false;
        }

        public override void Stop()
        {
        }
    }

    [System.Serializable]
    public class AddItemToInventory : BaseTutStep
    {
        public ItemAndQuantity[] itemAndQuantity;
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            
            GameGlobalManager.ActionLocation = GameConst.RESOURCE_LOCATION.TUTORIAL_ADD_ITEM + tutorial.tutId;
            foreach (var item in itemAndQuantity)
            {
                GameDatabase.Instance.playerDataVariable.Value.Inventory.AddItem(item.item, item.amount);
            }

            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
            foreach (var item in itemAndQuantity)
            {
                GameDatabase.Instance.playerDataVariable.Value.Inventory.RemoveItem(item.item, item.amount);
            }
        }

        public override void Stop()
        {
        }
    }

    [System.Serializable]
    public class ShowHandAtEquip : BaseTutStep
    {
        public GameObjectVariable inventoryPanelAddress;
        private InventoryPanel _inventoryPanel;
        public CharacterEquipmentSlot targetSlotType;
        private InventorySlotUI _equipSlot;
        public float delayOpenInvPanel = 0.5f;
        public string content;
        public Vector2 offset;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);

            TutorialManager.ShowBlockInput();
            if (LogicUtils.IsScriptAddressNull(inventoryPanelAddress))
            {
                inventoryPanelAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            inventoryPanelAddress.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged()
        {
            inventoryPanelAddress.RemoveListener(OnValueChanged);
            Timing.CallDelayed(delayOpenInvPanel, Segment.RealtimeUpdate, () =>
            {
                TutorialManager.HideBlockInput();
                _inventoryPanel = inventoryPanelAddress.Value
                    .GetComponentInChildren<InventoryPanel>();
                _equipSlot = _inventoryPanel.Items.FirstOrDefault(x =>
                    x is InventorySlotUI slot && slot.Data.GetItem() is CharacterEquipmentItem) as InventorySlotUI;
                if (!string.IsNullOrWhiteSpace(content))
                {
                    TutorialManager.floatPopupCtrl.ShowData(content, _equipSlot.transform, offset);
                }

                TutorialManager.MakeHighlightElement(_equipSlot.gameObject);
                // var slotRectTransform = _equipSlot.GetComponent<RectTransform>();
                // var targetHandPos = slotRectTransform.TransformPoint(slotRectTransform.rect.center);
                TutorialManager.ShowHandAtTarget(_equipSlot.gameObject, () => { OnPress(); });
            });
        }


        private void OnPress()
        {
            _equipSlot.SelectItem();
            TutorialManager.floatPopupCtrl.Hide();
            TutorialManager.ResetAllHighlightElement();
            EndTut();
        }
    }

    [System.Serializable]
    public class FindBtnEquipItem : IFindButton
    {
        public GameObjectVariable rootAddress;

        public Button Find(GameObject goRoot)
        {
            var equipDetailPnl = goRoot.transform.GetComponentInChildren<EquipmentItemDetailPanel>();
            return equipDetailPnl.btnEquipment;
        }

        public GameObject Find()
        {
            return Find(rootAddress.Value).gameObject;
        }
    }

    #endregion

    #region daily reward

    /*[System.Serializable]
    public class FindFirstDayReward : IFindButton
    {
        public Button Find(GameObject goRoot)
        {
            var dailyRewardPnl = goRoot.GetComponentInChildren<PopupDailyRewards>();
            return dailyRewardPnl.items[0].GetComponentInChildren<Button>();
        }
    }*/

    #endregion

    #region lucky spin

    /*[System.Serializable]
    public class FindFreeBtnSpin : IFindButton, IResetAble
    {
        public Button Find(GameObject goRoot)
        {
            var luckySpinPanel = goRoot.GetComponentInChildren<LuckySpinPanel>();
            return luckySpinPanel.btnSpinNormal.GetComponentInChildren<Button>();
        }

        public void Reset()
        {
            GlobalVariables.Instance.playerDataVariable.Value.luckySpinSave?.Reset();
        }
    }*/

    #endregion

    #region quest

    /*[System.Serializable]
    public class FindQuestClaimBtn : IFindButton, IResetAble
    {
        public Button Find(GameObject goRoot)
        {
            var questPanel = goRoot.GetComponentInChildren<QuestPanel>();
            var target = questPanel.items.FirstOrDefault(x => x.Data.IsCanClaim).claimBtn;
            return target;
        }

        public void Reset()
        {
            // GlobalVariables.Instance.playerDataVariable.Value.luckySpinSave?.Reset();
        }
    }*/

    #endregion

    #region treasure

    /*[System.Serializable]
    public class FindTreasureClaimBtn : IFindButton, IResetAble
    {
        public Button Find(GameObject goRoot)
        {
            var treasureLevelPanel = goRoot.GetComponentInChildren<TreasureLevelPanel>();
            var indexTarget = Mathf.Max(0, treasureLevelPanel.targetScroll);
            var claimAbleItem = treasureLevelPanel.items[indexTarget];

            return claimAbleItem.btnClaim;
        }

        public void Reset()
        {
            // GlobalVariables.Instance.playerDataVariable.Value.luckySpinSave?.Reset();
        }
    }*/

    #endregion

    #region Condition

    [System.Serializable]
    public class CheckMenuBarOpen : IConditionStep
    {
        public GameObjectVariable menuBtnAddress;

        public bool IsNeedPlay(Tutorial tutorial)
        {
            Debug.Log("Tutabc is need play");
            return HomeView.Instance.CurScreenChangeButton !=
                   menuBtnAddress.Value.GetComponentInChildren<ScreenChangeButton>();
        }
    }


    [System.Serializable]
    public class CheckFeatureState : IConditionStep
    {
        [SerializeReference] public ILockFeature lockFeature;
        public bool requiredLockState;

        public bool IsNeedPlay(Tutorial tutorial)
        {
            return requiredLockState == !lockFeature.IsAvailable();
        }
    }

    [System.Serializable]
    public class ConditionMenuBarOpen : BaseCondition
    {
        public GameObjectVariable menuBtnTargetAddress;
        private EazyTabNGUI _eazyTabNgui;

        public override bool IsMeetCondition()
        {
            return HomeView.Instance.CurScreenChangeButton !=
                   menuBtnTargetAddress.Value.GetComponentInChildren<ScreenChangeButton>();
        }

        protected override void Active()
        {
            // _eazyTabNgui = menuBtnTargetAddress.Value.GetComponent<EazyTabNGUI>();
            // _eazyTabNgui.EventOnPressed.AddListener(OnPress);
            // _eazyTabNgui.EventOnUnPress.AddListener(OnUnPress);
        }

        private void OnUnPress(int arg0)
        {
            callbackConditionStateChanged?.Invoke();
        }

        private void OnPress(int arg0)
        {
            callbackConditionStateChanged?.Invoke();
        }

        protected override void DeActive()
        {
            // _eazyTabNgui?.EventOnPressed.RemoveListener(OnPress);
            // _eazyTabNgui?.EventOnUnPress.RemoveListener(OnUnPress);
        }
    }

    [System.Serializable]
    public class ConditionAfterFirstTime : BaseCondition
    {
        public override bool IsMeetCondition()
        {
            return DataPlayer.alldata.firstTimeEnterGame == false;
        }

        protected override void Active()
        {
        }

        protected override void DeActive()
        {
        }
    }

    [Serializable]
    public class ConditionAfterLose : BaseCondition
    {
        public override bool IsMeetCondition()
        {
            Debug.Log($"Check ConditionAfterLose {DataPlayer.alldata.IsLastResultLose}");
            return DataPlayer.alldata.IsLastResultLose;
        }

        protected override void Active()
        {
        }

        protected override void DeActive()
        {
        }
    }

    [Serializable]
    public class ConditionAfterUnlockMap : BaseCondition, MMEventListener<AfterUnlockMapEvent>
    {
        public int map;
        [NonSerialized] private bool _result = false;

        public override bool IsMeetCondition()
        {
            return _result;
        }

        protected override void Active()
        {
            MMEventManager.RemoveListener(this);
            MMEventManager.AddListener(this);
        }

        protected override void DeActive()
        {
            MMEventManager.RemoveListener(this);
        }

        public void OnMMEvent(AfterUnlockMapEvent eventType)
        {
            if (eventType.map == map)
            {
                _result = true;
                callbackConditionStateChanged?.Invoke();
                DeActive();
            }
        }
    }

    [System.Serializable]
    public class ConditionMemoryPlaying : BaseCondition
    {
        public override bool IsMeetCondition()
        {
            var memory = PlayerPrefs.GetString("tut_playing", "none");
            return memory == ((Tutorial)_infoCheck).tutId;
        }

        protected override void Active()
        {
        }

        protected override void DeActive()
        {
        }
    }

    [System.Serializable]
    public class ConditionAfterTutDone : BaseCondition
    {
        public string targetTutId;

        public override bool IsMeetCondition()
        {
            return GameDatabase.Instance.playerDataVariable.Value.DoneTuts.IndexOf(targetTutId) >= 0;
        }

        protected override void Active()
        {
            GameDatabase.Instance.playerDataVariable.AddListener(OnPlayerDataChanged);
        }

        private void OnPlayerDataChanged()
        {
            if (IsMeetCondition())
            {
                callbackConditionStateChanged?.Invoke();
                DeActive();
            }
        }

        protected override void DeActive()
        {
            GameDatabase.Instance.playerDataVariable.RemoveListener(OnPlayerDataChanged);
        }
    }

    [System.Serializable]
    public class ConditionClearStage : BaseCondition
    {
        public int chapter;
        public int wave; //-1 mean all clear

        public override bool IsMeetCondition()
        {
            var bestMap = GameDatabase.Instance.playerDataVariable.Value.dataMap.mapUnlocked;
            if (bestMap < chapter)
            {
                return false;
            }

            if (wave == -1 && chapter < bestMap) return true;
            var bestWave = GameDatabase.Instance.playerDataVariable.Value.dataMap.wavePassed;
            if (wave >= 1 && bestWave >= wave)
            {
                return true;
            }

            return false;
        }

        protected override void Active()
        {
            //only editor need listen
#if UNITY_EDITOR
            GameDatabase.Instance.playerDataVariable.AddListener(OnPlayerDataChanged);
#endif
        }

        private void OnPlayerDataChanged()
        {
            if (IsMeetCondition())
            {
                callbackConditionStateChanged?.Invoke();
                DeActive();
            }
        }

        protected override void DeActive()
        {
#if UNITY_EDITOR
            GameDatabase.Instance.playerDataVariable.RemoveListener(OnPlayerDataChanged);
#endif
        }
    }

    /*[System.Serializable]
    public class ConditionQuestCanClaim : BaseCondition, MMEventListener<QuestSuccessEvent>
    {
        public QuestDataConfigVariable questDataConfig;

        public override bool IsMeetCondition()
        {
            //always quest is today
            foreach (var q in questDataConfig.Value.questItems)
            {
                if (q.IsCanClaim)
                {
                    return true;
                }
            }

            return false;
        }


        protected override void Active()
        {
            MMEventManager.AddListener(this);
        }

        private void ValidateCondition()
        {
            if (IsMeetCondition())
            {
                callbackConditionStateChanged?.Invoke();
                DeActive();
            }
        }

        protected override void DeActive()
        {
            MMEventManager.RemoveListener(this);
        }

        public void OnMMEvent(QuestSuccessEvent eventType)
        {
            callbackConditionStateChanged?.Invoke();
            DeActive();
        }
    }*/

    /*[System.Serializable]
    public class ConditionTreasureCanClaim : BaseCondition
    {
        public DataTreasureLevelVariable dataTreasure;

        public override bool IsMeetCondition()
        {
            dataTreasure.ValidStateReward();
            //always quest is today
            foreach (var q in dataTreasure.Value.milestones)
            {
                if (q.CanClaim)
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Active()
        {
            //only editor need listen
#if UNITY_EDITOR
            GlobalVariables.Instance.playerDataVariable.AddListener(OnPlayerDataChanged);
#endif
        }

        private void OnPlayerDataChanged()
        {
            if (IsMeetCondition())
            {
                callbackConditionStateChanged?.Invoke();
                DeActive();
            }
        }

        protected override void DeActive()
        {
#if UNITY_EDITOR
            GlobalVariables.Instance.playerDataVariable.RemoveListener(OnPlayerDataChanged);
#endif
        }
    }*/

    #endregion
}