using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ilumisoft.VisualStateMachine;
using MoreMountains.Tools;
using PrimeTween;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using TMPro;
using UIWidgets;
using UIWidgets.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public abstract class BaseInventoryPanel : ListViewCustom<InventorySlotUI, SlotInventory>,
        MMEventListener<BehaviorInventoryEvent>
    {
        public static bool skipReload = false;
        public CategoryPanel categoryPanel;
        public CategoryInfo[] displayCategory;
        public int TabIndex { get; set; }

        public int reverseSlot = 5;
        private string _sortModeKey;
        public GameObject inventoryPanel;
        private ISortInventory _sortMethod;
        public StateMachine[] stateMachines;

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
                SetStateMachine(string.IsNullOrWhiteSpace(_sortModeKey) ? "default" : _sortModeKey);
            }
        }

        private ISortInventory SortMethod
        {
            get
            {
                if (_sortMethod == null)
                {
                    _sortMethod = new InventorySortRarity();
                }

                return _sortMethod;
            }
        }

        private Dictionary<string, ISortInventory> sortDict =
            new Dictionary<string, ISortInventory>()
            {
                { "", new InventorySortRarity() },
                { "default", new InventorySortRarity() },
                { "level", new InventorySortLevel() },
                { "rarity", new InventorySortRarity() },
                { "slot", new InventorySortSlot() },
            };


        public virtual void ChooseCategory(int tabIndex)
        {
            var categoryInfo = categoryPanel == null
                ? new CategoryInfo() { IsAll = true }
                : categoryPanel.GetItemsActive()[tabIndex].Data;
            var slots = GameDatabase.Instance.playerDataVariable.Value.inventory.slots.FindAll(x =>
                (categoryInfo.IsAll || x.category.ToString() == categoryInfo.categoryItem.ID) &&
                x.dataExtend is { IsEquip: false } &&
                x.GetItem() != null && x.GetItem() is CharacterEquipmentItem equipt &&
                Array.Find(displayCategory, y => y.categoryItem.ID == equipt.characterEquipmentSlot.ID) != null
            );
            //    var slots = new List<SlotInventory>();
            if (slots.Count < reverseSlot)
            {
                var step = reverseSlot - slots.Count;
                for (var i = 0; i < step; i++)
                {
                    slots.Add(new SlotInventory() { Empty = true, category = "" });
                }
            }

            DataSource = slots.ToObservableList();
            DataSource.Comparison = Comparison;
            // UpdateSlot();
            TabIndex = tabIndex;
            inventoryPanel.SetActive(true);

            SetStateMachine(string.IsNullOrWhiteSpace(_sortModeKey) ? "default" : _sortModeKey);
        }

        public virtual void OnMMEvent(BehaviorInventoryEvent eventType)
        {
            if (!skipReload)
                Reload();
        }


        protected void SetStateMachine(string state)
        {
            foreach (var s in stateMachines)
            {
                s.TriggerByLabel(state);
            }
        }

        protected int Comparison(SlotInventory x, SlotInventory y)
        {
            return SortMethod.Comparison(x, y);
            var rank1 = y.GetRank();
            var rank2 = x.GetRank();
            if (rank1 == rank2)
            {
                if (x.GetItem() is CharacterEquipmentItem equip1 && y.GetItem() is CharacterEquipmentItem equip2)
                {
                    var compareCate = equip1.category.GetHashCode().CompareTo(equip2.category.GetHashCode());
                    if (compareCate == 0)
                    {
                        return String.Compare(x.item, y.item, StringComparison.Ordinal); //for performance
                        // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
                        // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
                        // return index1.CompareTo(index2);
                    }
                    else
                    {
                        return compareCate;
                    }
                }
                else
                {
                    return String.Compare(x.item, y.item, StringComparison.Ordinal);
                    // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
                    // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
                    // return index1.CompareTo(index2);
                }
            }
            else
            {
                return y.GetRank().CompareTo(x.GetRank());
            }
        }

        public virtual void Reload()
        {
            ChooseCategory(TabIndex);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            var listCategories = new List<CategoryInfo>
            {
                new CategoryInfo()
                {
                    IsAll = true
                }
            };
            for (var i = 0; i < displayCategory.Length; ++i)
            {
                listCategories.Add(displayCategory[i]);
            }

            if (categoryPanel != null)
            {
                categoryPanel.DataSource = listCategories;
                var tabs = categoryPanel.GetComponent<EazyGroupTabNGUI>();
                tabs.GroupTab.Clear();
                var activeItems = categoryPanel.GetItemsActive();
                for (var i = 0; i < activeItems.Count; ++i)
                {
                    tabs.GroupTab.Add(activeItems[i].GetComponent<EazyTabNGUI>());
                }

                OnChangeTab(tabs);
            }

            MMEventManager.AddListener(this);
            Inventory.onInventoryChangeEvent -= OnInventoryChanged; 
            Inventory.onInventoryChangeEvent += OnInventoryChanged; 
        }

        private void OnInventoryChanged(BehaviorInventoryEvent obj)
        {
            if (obj.inventory == GameDatabase.Instance.playerDataVariable.Value.inventory)
            {
                var item = obj.currentSlot.GetItem();
                if (item is CharacterEquipmentItem)
                {
                    if (obj.behaviorType != BehaviorType.DataChanged)
                    {
                        if (obj.currentSlot.quantity > 0)
                        {
                            DataSource.Add(obj.currentSlot);
                        }
                        else
                        {
                            DataSource.Remove(obj.currentSlot);
                        }
                    }
                }
            }
        }

        protected override void OnDisable()
        {
            Inventory.onInventoryChangeEvent -= OnInventoryChanged; 
            MMEventManager.RemoveListener(this);
            base.OnDisable();
        }

        private async void OnChangeTab(EazyGroupTabNGUI tabs)
        {
            await Task.Delay(0);
            tabs.changeTab(0);
        }
    }

    public class InventoryPanel : BaseInventoryPanel
    {
        [BoxGroup("Data")] [SerializeField] protected TMP_Text txtLevelCharacter, txtCharacterName;


        [BoxGroup("Model")] public GameObject attachmentModel;

        public int maxColum = 5;
        [BoxGroup("Data")] public StringVariable chooseCharacter;
        [BoxGroup("Data")] public StringVariable selectCharacter;
        public TMP_Text statAttack, statArmor;
        public Button arrowAnimAttack, arrowAnimArmor;

        [ReadOnly] public List<CharacterItem> CharacterItems { get; set; } = new List<CharacterItem>();
        private CharacterItem _currentCharacter;

        public GameEvent onShowNotice;

        public BoxModifyStatUI boxModifyPrefab;
        private static readonly int ViewDir = Shader.PropertyToID("_ViewDir");

        protected GameObject currentModel;

        public override void ChooseCategory(int tabIndex)
        {
            base.ChooseCategory(tabIndex);
            UpdateSlot();
        }

        void UpdateWeaponView()
        {
            /*if (!currentModel) return;
            var weaponEquip = GameDatabase.Instance.playerDataVariable.Value.inventory.slots.FirstOrDefault(x =>
                x.dataExtend != null && x.dataExtend.IsEquip &&
                x.GetItem<CharacterEquipmentItem>().category.ID.Contains("MainWeapon"));
            if (weaponEquip != null)
            {
                var hand = currentModel.transform.FindDeepChild(weaponEquip.GetItem<CharacterEquipmentItem>().boneEquip);
                hand.gameObject.DestroyAllChildren();
                Instantiate(weaponEquip.GetItem().Model, hand.transform);
            }
            else
            {
                var hand = currentModel.transform.FindDeepChild("HandWeapon");
                hand.gameObject.DestroyAllChildren();
            }*/
        }

        private void UpdateSlot()
        {
            //     await Task.Delay(100);
            /*var listUnEquip = listEquipmentSlot.FindAll(x => x.SlotInventory == null);

            foreach (var item in listUnEquip
                         .SelectMany(equipmentSlot => Items.FindAll(x => x is InventorySlotUI slot &&
                                                                         slot.Data != null &&
                                                                         slot.Data.category.ToString()
                                                                             .Equals(equipmentSlot.categoryItem.ID))))
            {
                (item as InventorySlotUI).UpdateView(true);
            }

            UpdateStat();*/
        }


        protected bool enableState = false;


        protected override void OnEnable()
        {
            enableState = true;
            base.OnEnable();

            if (chooseCharacter != null)
            {
                chooseCharacter.Value = selectCharacter.Value;
                selectCharacter.AddListener(OnChooseCharacter);
                OnChooseCharacter();
            }
            UpdateStat();
        }

        private void LateUpdate()
        {
            if (enableState)
            {
                enableState = false;
            }

            if (Math.Abs(finalValueArmor - tempArmor) > float.Epsilon)
            {
                arrowAnimArmor.interactable = finalValueArmor < tempArmor;

                if (tweenArmor.duration != 0)
                {
                    tweenArmor.Stop();
                }

                tweenArmor = Tween.Custom((float)finalValueArmor, (float)tempArmor, duration: 1,
                        onValueChange: newVal => statArmor.text = StringUtils.convertMoneyAndAddText((long)newVal))
                    .OnComplete(
                        () =>
                        {
                            arrowAnimArmor.gameObject.SetActive(false);
                            tweenArmor = default;
                        });

                arrowAnimArmor.gameObject.SetActive(true);
            }

            if (Math.Abs(finalValueAttack - tempAttack) > float.Epsilon)
            {
                arrowAnimAttack.interactable = finalValueAttack < tempAttack;
                if (tweenAttack.duration != 0)
                {
                    tweenArmor.Stop();
                }

                tweenAttack = Tween.Custom((float)finalValueAttack, (float)tempAttack, duration: 1,
                        onValueChange: newVal => statAttack.text = StringUtils.convertMoneyAndAddText((long)newVal))
                    .OnComplete(
                        () =>
                        {
                            arrowAnimAttack.gameObject.SetActive(false);
                            tweenAttack = default;
                        });
                arrowAnimAttack.gameObject.SetActive(true);
            }

            finalValueArmor = tempArmor;
            finalValueAttack = tempAttack;


            /*if (observeStat.Count > 0)
            {
                /*List<StatModifyInfo> modify = new List<StatModifyInfo>();
                int loop = 0;
                while (observeStat.Count > 0 && loop < 1000)
                {
                    loop++;
                    var modfiers = observeStat.FindAll(x => x.modifier.StatID == observeStat[0].modifier.StatID);
                    double value = 0;
                    foreach (var modifer in modfiers)
                    {
                        value += modifer.modifier.stat.valueConfig.GetValueLevel(modifer.slot.dataExtend.Level) *
                                 (modifer.BehaviorType == BehaviorType.Equip ? 1 : -1);
                    }

                    if (value != 0)
                    {
                        modify.Add(new StatModifyInfo()
                        {
                            stat = observeStat[0].modifier.StatItem,
                            changeValue = (float)value
                        });
                    }

                    var statID = observeStat[0].modifier.StatID;

                    observeStat.RemoveAll(x => x.modifier.StatID == statID);
                }

                var boxModifyStatUI = Instantiate(boxModifyPrefab, FindObjectOfType<ItemDetailMainPanel>().transform);
                boxModifyStatUI.DataSource = modify;
                observeStat.Clear();
            }*/
        }


        private void OnChooseCharacter()
        {
            /*CharacterItems = CharacterCollection.Instance.GetItems();
            _currentCharacter = CharacterItems.Find(x => x.ID == selectCharacter.Value);
            AddCharacterModel(_currentCharacter);
            UpdateStat();
            UpdateWeaponView();*/
        }

        protected override void OnDisable()
        {
            if (chooseCharacter != null)
            {
                selectCharacter.RemoveListener(OnChooseCharacter);
                attachmentModel.SetActive(false);
            }

            base.OnDisable();
            categoryPanel.DataSource.Clear();
            GameDatabase.Instance.playerDataVariable.Raise();
        }


        public override void OnMMEvent(BehaviorInventoryEvent eventType)
        {
            base.OnMMEvent(eventType);

            UpdateStat();
            onShowNotice.Raise();
            if (eventType.behaviorType == BehaviorType.Equip || eventType.behaviorType == BehaviorType.UnEquip)
            {
                if (eventType.currentSlot.GetItem() is CharacterEquipmentItem equip)
                {
                    UpdateStat();
                    /*var boosters = equip.GetBoosters(eventType.currentSlot.GetRank());
                    foreach (var booster in boosters)
                    {
                        observeStat.Add(new StatModiferBehavior()
                        {
                            BehaviorType = eventType.behaviorType,
                            modifier = booster,
                            slot = eventType.currentSlot
                        });
                    }*/
                }

                UpdateWeaponView();
            }
        }

        public class StatModiferBehavior
        {
            public StatModiferConfig modifier;
            public BehaviorType BehaviorType;
            public SlotInventory slot;
        }


        protected List<StatModiferBehavior> observeStat = new List<StatModiferBehavior>();

        protected double finalValueAttack, finalValueArmor;
        protected double tempAttack, tempArmor;
        protected Tween tweenAttack, tweenArmor;

        public StatSO characterStatsSO;
        public PlaneDataVariable planeDataVariable;


        [Button]
        public void UpdateStat()
        {
            var equipSlot = GameDatabase.Instance.playerDataVariable.Value.inventory.slots.FindAll(x =>
                x.dataExtend != null &&
                x.dataExtend.IsEquip && x.GetItem<CharacterEquipmentItem>());

            var baseAtk = characterStatsSO.listStats.Find(x => x.statType == StatType.damage);
            var baseArmor = characterStatsSO.listStats.Find(x => x.statType == StatType.maxHp);
            List<StatModifier> modifierAtk = new List<StatModifier>();
            List<StatModifier> modifierHp = new List<StatModifier>();

            var planeData = new PlaneData();
            planeData.statSo = characterStatsSO;
            planeDataVariable.ApplyEquipmentEquip(planeData);

            if (enableState)
            {
                finalValueAttack = planeData.GetFinalValueStat(StatType.damage);
                finalValueArmor = planeData.GetFinalValueStat(StatType.maxHp);
                tempArmor = finalValueArmor;
                tempAttack = finalValueAttack;
                statAttack.text = StringUtils.convertMoneyAndAddText((long)finalValueAttack);
                statArmor.text = StringUtils.convertMoneyAndAddText((long)finalValueArmor);
                arrowAnimArmor.gameObject.SetActive(false);
                arrowAnimAttack.gameObject.SetActive(false);
            }
            else
            {
                tempAttack = planeData.GetFinalValueStat(StatType.damage);
                tempArmor = planeData.GetFinalValueStat(StatType.maxHp);
            }
            MMEventManager.TriggerEvent(new InfoCharacterChanged()
            {
                currentPower = (int)tempAttack,
                currentHp = (int)tempArmor
            });
        }


        protected virtual double CalculateFinalValue(List<StatModiferConfig> boosterStats, double baseValue)
        {
            /*double finalValue = baseValue;
            double sumPercentAdd = 0; // This will hold the sum of our "PercentAdd" modifiers

            for (int i = 0; i < boosterStats.Count; i++)
            {
                var mod = boosterStats[i];

                if (mod.statModType == StatModType.Flat)
                {
                    finalValue += mod.stat.GetValueAtLevel(mod.Level);
                }
                else if (mod.statModType == StatModType.PercentAdd) // When we encounter a "PercentAdd" modifier
                {
                    sumPercentAdd +=
                        mod.stat.GetValueAtLevel(mod.Level); // Start adding together all modifiers of this type

                    // If we're at the end of the list OR the next modifer isn't of this type
                    if (i + 1 >= boosterStats.Count || boosterStats[i + 1].statModType != StatModType.PercentAdd)
                    {
                        finalValue *=
                            1 + sumPercentAdd; // Multiply the sum with the "finalValue", like we do for "PercentMult" modifiers
                        sumPercentAdd = 0; // Reset the sum back to 0
                    }
                }
                else if (mod.statModType == StatModType.PercentMult) // Percent renamed to PercentMult
                {
                    finalValue *= 1 + mod.stat.GetValueAtLevel(mod.Level);
                }
            }

            return Math.Round(finalValue, 4);*/
            return 0f;
        }

        private void AddCharacterModel(CharacterItem characterItem)
        {
            if (attachmentModel != null)
            {
                attachmentModel.SetActive(true);
                attachmentModel.DestroyAllChildren();
                var model = Instantiate(characterItem.GetModel("UI"), attachmentModel.transform);
                currentModel = model;
                model.SetLayerRecursively(LayerMask.NameToLayer("UI"));
                SetCharacterName(characterItem);
                var block = new MaterialPropertyBlock();
                var renders = model.GetComponentsInChildren<Renderer>();
                block.SetInt(ViewDir, 1);
                foreach (var render in renders)
                {
                    render.SetPropertyBlock(block);
                }
                // var currentLevelUpgrade = VariablesAndEventsRegister.Instance.mainGameSaveData.Value.listCharacter
                //     .Find(x => x.characterId.Equals(characterItem.ID))
                //     .characterLevelUpgrade;
                // var inventory = AddInventory(characterItem, out var statInstances);
                // AddStatsInfo(characterItem, statInstances);
                // AddCharacter(inventory, statInstances, currentLevelUpgrade);
            }
        }

        private void SetCharacterName(CharacterItem characterItem)
        {
            /*txtCharacterName.text = characterItem.Name;
            var levelUpgrade = GameDatabase.Instance.playerDataVariable.Value.characterInventory.Find(x =>
                x.characterID.Equals(characterItem.ID));
            var level = levelUpgrade?.levelCharacter ?? 1;
            txtLevelCharacter.text = $"{level}";*/
        }

        private bool _isPause = false;
        protected override void Update()
        {
            if(_isPause) return;
            base.Update();
        }

        public void PauseListView()
        {
            _isPause = true;
        }

        public void ResumeListView()
        {
            _isPause = false;
        }
    }

    [Serializable]
    public struct InfoCharacterChanged
    {
        public int currentHp;
        public int currentPower;
    }


    public interface ISortInventory
    {
        public int Comparison(SlotInventory x, SlotInventory y);
    }

    [System.Serializable]
    public class InventorySortBasic : ISortInventory
    {
        public int Comparison(SlotInventory x, SlotInventory y)
        {
            var rank1 = y.GetRank();
            var rank2 = x.GetRank();
            if (rank1 == rank2)
            {
                if (x.GetItem() is CharacterEquipmentItem equip1 && y.GetItem() is CharacterEquipmentItem equip2)
                {
                    var compareCate = equip1.category.GetHashCode().CompareTo(equip2.category.GetHashCode());
                    if (compareCate == 0)
                    {
                        return String.Compare(x.item, y.item, StringComparison.Ordinal); //for performance
                        // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
                        // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
                        // return index1.CompareTo(index2);
                    }
                    else
                    {
                        return compareCate;
                    }
                }
                else
                {
                    return String.Compare(x.item, y.item, StringComparison.Ordinal);
                    // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
                    // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
                    // return index1.CompareTo(index2);
                }
            }
            else
            {
                return y.GetRank().CompareTo(x.GetRank());
            }
        }
    }


    [System.Serializable]
    public abstract class InventorySortMethod : ISortInventory
    {
        protected int _xPriority;
        protected int _yPriority;
        protected SlotInventory _slotX;
        protected SlotInventory _slotY;
        protected CharacterEquipmentItem _item1;
        protected CharacterEquipmentItem _item2;
        protected ItemInstance info1;
        protected ItemInstance info2;
        protected int result;

        public int Comparison(SlotInventory x, SlotInventory y)
        {
            _slotX = x;
            _slotY = y;
            _xPriority = x.Empty ? 0 : 1;
            _yPriority = y.Empty ? 0 : 1;
            if (x.Empty || y.Empty)
            {
                return _yPriority.CompareTo(_xPriority);
            }

            _item1 = x.GetItem<CharacterEquipmentItem>();
            _item2 = y.GetItem<CharacterEquipmentItem>();

            info1 = x.dataExtend as ItemInstance;
            info2 = y.dataExtend as ItemInstance;
            return DoComparison(x, y);
        }

        protected abstract int DoComparison(SlotInventory x, SlotInventory y);

        protected virtual bool DoComparisonLevel(out int result, bool isReverse = true)
        {
            _xPriority = info1.levelItem;
            _yPriority = info2.levelItem;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);

            return result != 0;
        }

        protected virtual bool DoComparisonRarity(out int result, bool isReverse = true)
        {
            _xPriority = info1.ItemRarity.level;
            _yPriority = info2.ItemRarity.level;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);

            return result != 0;
        }

        protected virtual bool DoComparisonItemTier(out int result, bool isReverse = true)
        {
            _xPriority = _item1.equipmentSet.itemTier.level;
            _yPriority = _item2.equipmentSet.itemTier.level;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);

            return result != 0;
        }

        protected virtual bool DoComparisonSlot(out int result, bool isReverse = false)
        {
            _xPriority = _item1.characterEquipmentSlot.priority;
            _yPriority = _item2.characterEquipmentSlot.priority;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);

            return result != 0;
        }

        protected virtual bool DoComparisonID(out int result, bool isReverse = false)
        {
            _xPriority = _item1.Code;
            _yPriority = _item2.Code;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);

            return result != 0;
        }
    }

    [System.Serializable]
    public class InventorySortLevel : InventorySortMethod
    {
        protected override int DoComparison(SlotInventory x, SlotInventory y)
        {
            if (DoComparisonLevel(out result))
            {
                return result;
            }

            if (DoComparisonItemTier(out result))
            {
                return result;
            }

            if (DoComparisonRarity(out result))
            {
                return result;
            }


            if (DoComparisonSlot(out result))
            {
                return result;
            }

            DoComparisonID(out result);
            return result;
        }
    }

    [System.Serializable]
    public class InventorySortRarity : InventorySortMethod
    {
        protected override int DoComparison(SlotInventory x, SlotInventory y)
        {
            if (DoComparisonRarity(out result))
            {
                return result;
            }

            if (DoComparisonItemTier(out result))
            {
                return result;
            }


            if (DoComparisonLevel(out result))
            {
                return result;
            }


            if (DoComparisonSlot(out result))
            {
                return result;
            }

            DoComparisonID(out result);
            return result;
        }
    }

    [System.Serializable]
    public class InventorySortMergeRarity : InventorySortMethod
    {
        private RecipeController _recipeController;
        public static int instanceCount = 0;


        private bool DoComparisonMergeRecipe(out int result, bool isReverse = true)
        {
            result = 0;
            if (_recipeController != null)
            {
                _xPriority = _recipeController.IsMaterialMerge(_slotX) ? 1 : 0;
                _yPriority = _recipeController.IsMaterialMerge(_slotY)  ? 1 : 0;
                // Debug.Log($"Check Can Merge Recipe {_slotX} {_slotY}");
                result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);
            }

            return result != 0;
        }
        protected bool DoComparisonMerge(out int result, bool isReverse = true)
        {
            _xPriority = GameDatabase.Instance.combineCacheData.IsCanMerge(_slotX) ? 1 : 0;
            _yPriority = GameDatabase.Instance.combineCacheData.IsCanMerge(_slotY) ? 1 : 0;
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);


            return result != 0;
        }
        
        protected bool DoComparisonMaterialType(out int result, bool isReverse = false)
        {
            _xPriority = _item1 == null ? 0 : 1;
            _yPriority = _item2 == null ? 0 : 1;
            if (_xPriority == 0 && _xPriority == _yPriority)
            {
                _xPriority = _slotX.GetItem<EquipmentBlueprintItem>().rarity.level;
                _yPriority = _slotY.GetItem<EquipmentBlueprintItem>().rarity.level;
            }
            result = isReverse ? _yPriority.CompareTo(_xPriority) : _xPriority.CompareTo(_yPriority);


            return result != 0;
        }

        protected override int DoComparison(SlotInventory x, SlotInventory y)
        {
            if (DoComparisonMaterialType(out result))
            {
                return result;
            }
            
            if (DoComparisonMergeRecipe(out result))
            {
                return result;
            }
            
            if (DoComparisonMerge(out result))
            {
                return result;
            }

            if (DoComparisonRarity(out result))
            {
                return result;
            }

            if (DoComparisonItemTier(out result))
            {
                return result;
            }


            if (DoComparisonLevel(out result))
            {
                return result;
            }


            if (DoComparisonSlot(out result))
            {
                return result;
            }

            DoComparisonID(out result);
            return result;
        }



        public void SetRecipeMergeCtrl(RecipeController recipeMergeCtrl)
        {
            _recipeController = recipeMergeCtrl;
        }
    }

    [System.Serializable]
    public class InventorySortSlot : InventorySortMethod
    {
        protected override int DoComparison(SlotInventory x, SlotInventory y)
        {
            if (DoComparisonSlot(out result))
            {
                return result;
            }


            if (DoComparisonItemTier(out result))
            {
                return result;
            }

            if (DoComparisonRarity(out result))
            {
                return result;
            }


            if (DoComparisonLevel(out result))
            {
                return result;
            }

            DoComparisonID(out result);
            return result;

            /*//compare slot
            if (_xPriority !=
                _yPriority)
            {
                return _yPriority.CompareTo(_xPriority);
            }

            //compare item tier
            _xPriority = _item1.equipmentSet.itemTier.level;
            _yPriority = _item2.equipmentSet.itemTier.level;
            if (_xPriority !=
                _yPriority)
            {
                //high quality before
                return _xPriority.CompareTo(_yPriority);
            }

            //compare rarity
            _xPriority = info1.ItemRarity.level;
            _yPriority = info2.ItemRarity.level;
            if (_xPriority !=
                _yPriority)
            {
                //high rarity before
                return _xPriority.CompareTo(_yPriority);
            }

            //compare level
            _xPriority = info1.levelItem;
            _yPriority = info2.levelItem;
            //high level before
            return _xPriority.CompareTo(_yPriority);*/
        }
    }
}