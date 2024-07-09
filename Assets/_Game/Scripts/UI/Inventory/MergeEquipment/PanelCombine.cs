// using System;
// using System.Collections.Generic;
// using System.Linq;
// using BehaviorDesigner.Runtime;
// using com.ootii.Geometry;
// using EazyEngine.UI;
// using MoreMountains.Feedbacks;
// using MoreMountains.Tools;
// using PrimeTween;
// using ScriptableObjectArchitecture;
// using Sirenix.Serialization;
// using SpaceShip.Core;
// using SpaceShip.Equipment;
// using UIWidgets;
// using UIWidgets.Extensions;
// using UnityEngine;
// using UnityEngine.EventSystems;
// using UnityEngine.UI;
// using UnityExtensions.Tween;
// using Random = UnityEngine.Random;
//
// namespace SpaceShip.UI
// {
//     public class PanelCombine : ListViewCustom<InventorySlotUI, SlotInventory>
//     {
//         public bool allWeapon;
//         public BoolVariable combinePet;
//         public SlotInventoryVariable slotSelect;
//         public SlotMergeItemUI[] requireMerge;
//         public SlotMergeItemUI resultMerge;
//         public Image circleFill;
//         public Button btnCombine;
//         public MMF_Player startAnimationMerge;
//         public UIElement containerListWeapon, statPanel;
//         public UIElement tapToContinue, tapToClose;
//         // public DisplayBoosterStatUpRank boxDisplayBooster;
//         // public ItemDisplayBoosterUpRank mainStat;
//         public Button btnAgain;
//         public void ReCombine()
//         {
//             GetComponent<UIElement>().close(true);
//             GetComponent<UIElement>().show(true);
//         }
//
//
//         protected override void OnEnable()
//         {
//             base.OnEnable();
//             IsEquip = false;
//             SelectSlot();
//             tapToContinue.close();
//             tapToClose.show();
//             slotSelect.AddListener(SelectSlot);
//             if (btnAgain)
//             {
//                 btnAgain.gameObject.SetActive(false);
//             }
//             ItemsEvents.PointerClick.AddListener(ClickItem);
//         }
//
//         private void ClickItem(int index, ListViewItem arg1, PointerEventData arg2)
//         {
//             WrapSelectItem(index);
//         }
//
//         protected override void OnDisable()
//         {
//             base.OnDisable();
//             slotSelect.RemoveListener(SelectSlot);
//             ItemsEvents.PointerClick.RemoveListener(ClickItem);
//         }
//         
//
//         public void Again()
//         {
//             GetComponent<UIElement>().close(true);
//             GetComponent<UIElement>().show(true);
//         }
//
//         private void SelectSlot()
//         {
//             List<SlotInventory> slots = null;
//             SlotInventory mainSlot = null;
//             if (!allWeapon  )
//             {
//                 mainSlot = slotSelect.Value;
//                  slots = GameDatabase.Instance.playerDataVariable.Value.Inventory.slots.FindAll(x =>
//                     x.item == slotSelect.Value.item && x.dataExtend != null &&
//                     x.dataExtend.Rank == slotSelect.Value.dataExtend.Rank);
//                 btnCombine.gameObject.SetActive(false);
//
//                 if (slotSelect.Value.dataExtend.IsEquip)
//                 {
//                     IsEquip = true;
//                 }
//
//                 slots.Remove(slotSelect.Value);
//             }
//             else
//             {
//                 slots = new List<SlotInventory>();
//                 BaseInventoryPanel inventoryPanel = combinePet.Value ? FindObjectOfType<InventoryPetPanel>() :  FindObjectOfType<InventoryPanel>();
//                 for (int i = inventoryPanel.DataSource.Count - 1; i >= 0; --i)
//                 {
//                     slots.Add(inventoryPanel.DataSource[i]);
//                 }
//                 btnCombine.gameObject.SetActive(false);
//             }
//
//             slots.RemoveAll(x => x.dataExtend != null && x.dataExtend.Rank == 4);
//             // if (slots.Count < 4)
//             // {
//             //     var emptyCount = 4 - slots.Count;
//             //     for (int i = 0; i < emptyCount; ++i)
//             //     {
//             //         slots.Add(new SlotInventory()
//             //         {
//             //             Empty = true
//             //         });
//             //     }
//             // }
//             containerListWeapon.show(true);
//             statPanel.close(true);
//             DataSource = slots.ToObservableList();
//             DataSource.Comparison = Comparison;
//             IExtendData upgradeData = null;
//
//             if (!allWeapon)
//             {
//                 upgradeData = (IExtendData) SerializationUtility.CreateCopy(mainSlot.dataExtend);
//                 upgradeData.Rank++;
//
//                 requireMerge[0].setData(mainSlot);
//             }
//
//             if (mainSlot != null)
//             {
//                 for (int i = 0; i < requireMerge.Length; ++i)
//                 {
//                     if (i == 0)
//                     {
//                         requireMerge[i].setData(mainSlot);
//                     }
//                     else
//                     {
//                         requireMerge[i].setData(new SlotInventory()
//                         {
//                             Empty = true
//                         });
//                         requireMerge[i].container.close(true);
//                     }
//
//                     requireMerge[i].gameObject.SetActive(true);
//                 }
//
//
//                 var highestLevel = requireMerge.Max(x => x.Data.dataExtend != null ? x.Data.dataExtend.Level : 0);
//                 upgradeData.Level = highestLevel;
//                 resultMerge.setData(new SlotInventory()
//                 {
//                     item = mainSlot.item,
//                     quantity = 1,
//                     category = mainSlot.category,
//                     Empty = false,
//                     dataExtend = upgradeData
//                 });
//                 resultMerge.GetOrAddComponent<CanvasGroup>().alpha = 0.5f;
//             }
//             else
//             {
//                 resultMerge.setData(new SlotInventory()
//                 {
//                     Empty = true,
//                 });
//                 for (int i = 0; i < requireMerge.Length; ++i)
//                 {
//                     requireMerge[i].setData(new SlotInventory()
//                     {
//                         Empty = true
//                     });
//                     requireMerge[i].container.close(true);
//
//                     requireMerge[i].gameObject.SetActive(true);
//                 }
//             }
//      
//             var countActive = requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length;
//             circleFill.fillAmount = (float)countActive / (float)requireMerge.Length;
//             if (countActive >= requireMerge.Length)
//             {
//                 circleFill.material.SetFloat("_DistortAmount", 0.05f);
//                 circleFill.material.SetFloat("_Glow", 2);
//             }
//             else
//             {
//                 circleFill.material.SetFloat("_DistortAmount", 0);
//                 circleFill.material.SetFloat("_Glow", 0);
//             }
//         }
//         
//         
//         private int Comparison(SlotInventory x, SlotInventory y)
//         {
//             var rank1 = y.GetRank();
//             var rank2 = x.GetRank();
//             if (rank1 == rank2)
//             {
//                 if (x.GetItem() is CharacterEquipmentItem equip1 && y.GetItem() is CharacterEquipmentItem equip2)
//                 {
//                     var compareCate = equip1.categoryItem.GetHashCode().CompareTo(equip2.categoryItem.GetHashCode());
//                     if (compareCate == 0)
//                     {
//                         return String.Compare(x.item, y.item, StringComparison.Ordinal); //for performance
//                         // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
//                         // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
//                         // return index1.CompareTo(index2);
//                     }
//                     else
//                     {
//                         return compareCate;
//                     }
//                 }
//                 else
//                 {
//                     return String.Compare(x.item, y.item, StringComparison.Ordinal);
//                     // var index1 = GameDatabase.Instance.items.FindIndex(a => a == x.GetItem());
//                     // var index2 = GameDatabase.Instance.items.FindIndex(a => a == y.GetItem());
//                     // return index1.CompareTo(index2);
//                 }
//             }
//             else
//             {
//                 return y.GetRank().CompareTo(x.GetRank());
//             }
//         }
//         public override ObservableList<SlotInventory> DataSource
//         {
//             get { return base.DataSource; }
//             set
//             {
//                 value.RemoveAll(x => x.Empty);
//                 if (value.Count < 4)
//                 {
//                     var emptyCount = 4 - value.Count;
//                     for (int i = 0; i < emptyCount; ++i)
//                     {
//                         value.Add(new SlotInventory() { Empty = true });
//                     }
//                 }
//
//                 base.DataSource = value;
//                 var activeItems = Items;
//                 foreach (var item in activeItems)
//                 {
//                     item.transform.localScale = Vector3.one;
//                 }
//             }
//         }
//
//         private SlotInventory _unSelectMemory;
//
//         private bool _isEquip;
//
//         private bool IsEquip
//         {
//             get { return _isEquip; }
//             set
//             {
//                 Debug.Log($"Equip Set Value {value}");
//                 _isEquip = value;
//             }
//         }
//
//         public void UnSelectItem(SlotMergeItemUI slot)
//         {
//             _unSelectMemory = slot.Data;
//             slot.setData(new SlotInventory()
//             {
//                 Empty = true
//             });
//             btnCombine.gameObject.SetActive(false);
//         }
//
//         public void OnDoneUnSelectItem(SlotMergeItemUI slot)
//         {
//             if (_unSelectMemory == null) return;
//             if (_unSelectMemory.dataExtend.IsEquip)
//             {
//                 IsEquip = false;
//             }
//
//             DataSource.Add(_unSelectMemory);
//             _unSelectMemory = null;
//     //        DataSource = DataSource;
//
//             // btnCombine.gameObject.SetActive(false);
//             var countActive = requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length;
//             Tween.UIFillAmount(circleFill, (float)countActive / (float)requireMerge.Length, 0.2f);
//             //    circleFill.fillAmount = (float)countActive / (float)requireMerge.Length;
//             if (countActive == 2 && slot == requireMerge[1])
//             {
//                 var scale = circleFill.transform.localScale;
//                 scale.x = -1;
//                 circleFill.transform.localScale = scale;
//             }
//             else
//             {
//                 var scale = circleFill.transform.localScale;
//                 scale.x = 1;
//                 circleFill.transform.localScale = scale;
//             }
//
//             if (countActive >= requireMerge.Length)
//             {
//                 circleFill.material.SetFloat("_DistortAmount", 0.05f);
//                 circleFill.material.SetFloat("_Glow", 2);
//             }
//             else
//             {
//                 circleFill.material.SetFloat("_DistortAmount", 0);
//                 circleFill.material.SetFloat("_Glow", 0);
//             }
//            // if(countActive )
//            if (allWeapon)
//            {
//                if (countActive <= 0)
//                {
//                    Invoke(nameof(UpdateAllList),0.01f);
//                }
//            }
//            else
//            {
//                Invoke(nameof(UpdateList),0.01f);
//            }
//           
//         }
//
//         
//         protected  void WrapSelectItem(int index)
//         {
//             SelectItem(GetItemComponent(index));
//             SelectedIndices.Remove(index);
//             SelectedIndex = -1;
//             if(cacheSlotSelect != null)
//                 RemoveList(cacheSlotSelect);
//             else
//             {
//                 UpdateAllList();
//             }
//         }
//
//  
//
//         protected SlotInventory cacheSlotSelect;
//
//         public void SelectItem(object item)
//         {
//             var slotItem = (InventorySlotUI)item;
//
//             var emptySlot = requireMerge.Find(x => x.Data.Empty);
//             if (emptySlot != null)
//             {
//                 if (slotItem.Data.dataExtend.IsEquip)
//                 {
//                     IsEquip = true;
//                 }
//
//                 emptySlot.setData(slotItem.Data);
//                 slotItem.content.gameObject.SetActive(false);
//                 // Tween.Delay(0.2f).OnComplete(() =>
//                 // {
//                 //     DataSource.Remove(slotItem.Data);
//                 //     DataSource = DataSource;
//                 // });
//           
//                 var countActive = requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length;
//                 if (countActive == 1)
//                 {
//                     cacheSlotSelect = null;
//                 }
//                 else
//                 {
//                     cacheSlotSelect = slotItem.Data;
//                 }
//              
//                 //    circleFill.fillAmount = (float)countActive / (float)requireMerge.Length;
//                 Tween.UIFillAmount(circleFill, (float)countActive / (float)requireMerge.Length, 0.3f);
//                 if (countActive >= requireMerge.Length)
//                 {
//                     circleFill.material.SetFloat("_DistortAmount", 0.05f);
//                     circleFill.material.SetFloat("_Glow", 1);
//                 }
//                 else
//                 {
//                     circleFill.material.SetFloat("_DistortAmount", 0);
//                     circleFill.material.SetFloat("_Glow", 0);
//                 }
//             }
//
//             emptySlot = requireMerge.Find(x => x.Data.Empty);
//             if (!emptySlot)
//             {
//                 btnCombine.gameObject.SetActive(true);
//             }
//
//             // if (requireMerge[0].Data.Empty)
//             // {
//             //     UpdateAllList();
//             // }
//             // else
//             // {
//             //     
//             // }
//          //   Invoke(nameof(UpdateList),0.01f);
//          
//
//         }
//
//         void RemoveList(SlotInventory slot)
//         {
//             DataSource.Remove(slot);
//             UpdateList();
//         }
//         void UpdateAllList()
//         {
//             if (!requireMerge[0].Data.Empty)
//             {
//                 BaseInventoryPanel inventoryPanel = combinePet.Value ? FindObjectOfType<InventoryPetPanel>() : FindObjectOfType<InventoryPanel>();
//                 // DataSource = inventoryPanel.DataSource.FindAll(x =>!x.Empty && x.dataExtend != null&&x.category == requireMerge[0].Data.category&&
//                 //                                              x.dataExtend.Rank == requireMerge[0].Data.dataExtend.Rank && !x.dataExtend.IsEquip && requireMerge.Find(y=>y.Data == x) == null).ToObservableList();
//                 var slots = new List<SlotInventory>();
//          
//                 for (int i =  0; i <inventoryPanel.DataSource.Count; ++i)
//                 {
//                     var x = inventoryPanel.DataSource[i];
//                     if(!inventoryPanel.DataSource[i].dataExtend.IsEquip && requireMerge.Find(y=>y.Data == inventoryPanel.DataSource[i]) == null &&x.category == requireMerge[0].Data.category&&
//                        x.dataExtend.Rank == requireMerge[0].Data.dataExtend.Rank  )
//                         slots.Add(inventoryPanel.DataSource[i]);
//                 }
//
//                 DataSource = slots.ToObservableList();
//                 DataSource.Comparison = Comparison;
//             }
//             else
//             {
//                 var slots = new List<SlotInventory>();
//                 BaseInventoryPanel inventoryPanel = combinePet.Value ? FindObjectOfType<InventoryPetPanel>() : FindObjectOfType<InventoryPanel>();
//                 for (int i =  0; i <inventoryPanel.DataSource.Count; ++i)
//                 {
//                     if(!inventoryPanel.DataSource[i].dataExtend.IsEquip && requireMerge.Find(y=>y.Data == inventoryPanel.DataSource[i]) == null && inventoryPanel.DataSource[i].dataExtend.Rank < 4)
//                          slots.Add(inventoryPanel.DataSource[i]);
//                 }
//                 
//                 DataSource = slots.ToObservableList();
//             }
//        
//   
//             UpdateList();
//         }
//         void UpdateList()
//         {
//             if (!requireMerge[0].Data.Empty)
//             {
//              
//                var sorted = requireMerge.ToList().FindAll(x =>!x.Data.Empty&& x.Data.dataExtend != null).OrderBy(x => x.Data.dataExtend.Level);
//                var highestLevel = sorted.ElementAt(sorted.Count() - 1).Data.dataExtend.Level;
//                if (allWeapon)
//                {
//                    resultMerge.setData(new SlotInventory()
//                    {
//                        dataExtend = new ItemInstance()
//                        {
//                            rank = requireMerge[0].Data.dataExtend.Rank + 1,
//                            levelItem = highestLevel
//                        }
//                    });
//                }
//                else
//                {
//                    var mainSlot = requireMerge[0].Data;
//                    resultMerge.setData(new SlotInventory()
//                    {
//                        item = mainSlot.item,
//                        quantity = 1,
//                        category = mainSlot.category,
//                        Empty = false,
//                        dataExtend = new ItemInstance()
//                        {
//                            rank = requireMerge[0].Data.dataExtend.Rank + 1,
//                            levelItem = highestLevel
//                        }
//                    });
//                }
//                resultMerge.container.show();
//             }
//             else
//             {
//
//                 resultMerge.container.close();
//             }
//         }
//
//         public void Combine()
//         {
//             if (requireMerge.FindAll(x => x.Data != null && !x.Data.Empty).Length == requireMerge.Length)
//             {
//                 startAnimationMerge?.PlayFeedbacks();
//                 btnCombine.gameObject.SetActive(false);
//                 int countComplete = 0;
//                 var slotResult = resultMerge.Data;
//                 slotResult.dataExtend.IsEquip = IsEquip;
//                 int levelHighest = requireMerge.Max(x => x.Data.dataExtend.Level);
//                 slotResult.dataExtend.Level = levelHighest;
//                 var cacheResult = resultMerge.Data;
//                 resultMerge.setData(new SlotInventory()
//                 {
//                     Empty = true
//                 });
//                 resultMerge.container.close(true);
//                 containerListWeapon.close();
//                 tapToContinue.GetComponent<Button>().interactable = false;
//                 tapToClose.GetComponent<Button>().interactable = false;
//                 foreach (var require in requireMerge)
//                 {
//                     require.AnimationMerge(resultMerge.transform, () =>
//                     {
//                         countComplete++;
//                         if (countComplete == requireMerge.Length)
//                         {
//                             tapToContinue.GetComponent<Button>().interactable = true;
//                             tapToClose.GetComponent<Button>().interactable = true;
//                             tapToContinue.show();
//                             tapToClose.close();
//                             if (!allWeapon)
//                             {
//                                 slotSelect.Value.dataExtend.Rank = slotResult.dataExtend.Rank;
//                                 slotSelect.Value.dataExtend.Level = slotResult.dataExtend.Level;
//                                 slotSelect.Value.dataExtend.IsEquip = slotResult.dataExtend.IsEquip;
//                                 // slotSelect.Value.dataExtend.IsEquip = IsEquip;
//                                 foreach (var requireSub in requireMerge)
//                                 {
//                                     if (requireSub.Data != slotSelect.Value)
//                                         GlobalVariables.instance.playerDataVariable.Value.inventory.RemoveItem(
//                                             requireSub.Data,
//                                             1);
//                                 }
//
//                                 // var slot = GlobalVariables.instance.playerDataVariable.Value.inventory.AddItem(
//                                 //      slotResult.GetItem(), 1, slotResult.dataExtend);
//                                 FindObjectOfType<EquipmentItemDetailPanel>()?.SetData(slotSelect.Value);
//                                 resultMerge.setData(slotResult);
//                             
//                                 resultMerge.HighLightResult();
//
//                             }
//                             else
//                             {
//                                 foreach (var requireSub in requireMerge)
//                                 {
//                                         GlobalVariables.instance.playerDataVariable.Value.inventory.RemoveItem(
//                                             requireSub.Data,
//                                             1);
//                                 }
//
//                                 var items = GameDatabase.Instance.GetItems<CharacterEquipmentItem>();
//                                 var itemRandom = items[Random.Range(0, items.Count())];
//                                 var slot = GlobalVariables.instance.playerDataVariable.Value.inventory.AddItem(itemRandom,
//                                     1,new ItemInstance()
//                                     {
//                                         rank = cacheResult.dataExtend.Rank,
//                                         Level =  cacheResult.dataExtend.Level,
//                                         
//                                     });
//                                 resultMerge.setData(slot);
//                                 
//                                 resultMerge.HighLightResult();
//                             }
//                      
//                             foreach (var requireSub in requireMerge)
//                             {
//                                 requireSub.setData(new SlotInventory()
//                                 {
//                                     Empty = true
//                                 });
//                                 requireSub.transform.localScale = Vector3.one * 0.8f;
//                                 requireSub.gameObject.SetActive(false);
//                             }
//
//                             statPanel.show();
//                    
//                             var characterEquipmentItem = resultMerge.Data.GetItem<CharacterEquipmentItem>();
//                             var currentRank = Mathf.Max(characterEquipmentItem.rank, resultMerge.Data.GetRank());
//                             if (characterEquipmentItem != null)
//                             {
//                                 var rankConfig =
//                                     characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == currentRank) ??
//                                     characterEquipmentItem.rankBoosterConfig.Find(x => x.rank <= currentRank);
//                                 var rankPreviousConfig =
//                                     characterEquipmentItem.rankBoosterConfig.Find(x => x.rank == currentRank - 1) ??
//                                     characterEquipmentItem.rankBoosterConfig.Find(x => x.rank <= currentRank - 1);
//                                 if (rankConfig != null && rankPreviousConfig != null)
//                                 {
//                                     var configList = rankConfig.boosters.ToList();
//                                     var previousConfigList = rankPreviousConfig.boosters.ToList();
//                                     var listBooster = new List<BoosterUpRankInfo>();
//                                     for (int i = 0; i < configList.Count; ++i)
//                                     {
//                                         listBooster.Add(new BoosterUpRankInfo()
//                                         {
//                                             config = i < configList.Count ? configList[i] : default,
//                                             previousConfig = i < previousConfigList.Count
//                                                 ? previousConfigList[i]
//                                                 : default,
//                                             level = resultMerge.Data.dataExtend.Level
//                                         });
//                                     }
//
//                                     boxDisplayBooster.DataSource = listBooster;
//                                 }
//
//
//                                 if (rankConfig != null && rankPreviousConfig != null)
//                                 {
//                                     mainStat.setData(new BoosterUpRankInfo()
//                                     {
//                                         config = rankConfig.mainBooster,
//                                         previousConfig = rankPreviousConfig.mainBooster,
//                                         level = resultMerge.Data.dataExtend.Level
//                                     });
//                                 }
//
//                                 mainStat.GetComponent<TweenPlayer>().restartAndDisable();
//                                 mainStat.GetComponent<TweenPlayer>().Play();
//
//                                 Debug.Log($"Merge rank {currentRank}");
//                                 MMEventManager.TriggerEvent(new CombineEquipEvent()
//                                 {
//                                     item = characterEquipmentItem.ID,
//                                     newRank = currentRank
//                                 });
//                                 if (btnAgain)
//                                 {
//                                     btnAgain.gameObject.SetActive(true);
//                                 }
//                             }
//                         }
//                     });
//                 }
//
//                 resultMerge.GetComponent<CanvasGroup>().alpha = 1;
//
//                 //  resultMerge.GetComponent<UIElement>().close(true);
//             }
//             else
//             {
//                 // GlobalVariables.Instance.eventShowPopup.Raise(new PopupInfo()
//                 // {
//                 //     title = "Notice",
//                 //     cancelText = "OK",
//                 //     message = "Select 3 weapon to merge"
//                 // });
//             }
//         }
//     }
// }