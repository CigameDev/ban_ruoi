using System.Collections;
using System.Collections.Generic;
using EazyEngine.Core;
using EazyEngine.UI;
using MoreMountains.Feedbacks;
using PrimeTween;
using SpaceShip.Core;
using SpaceShip.Equipment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class SlotMergeItemUI : BaseItem<SlotInventory>
    {
        public UIElement container;
        public Image icon;
        public TMP_Text levelWeapon;
        public ImageSpritePicker[] rankGraphics;
        public MMF_Player highlightPlayer;
        public Image iconSlotType;
        public GameObject equipped;

        public GameObject randomLayer;
        private CanvasGroup canvasGroup;
        private bool _isInit;
        private IShowItemInfoUI[] _showItemInfoUI;
        protected  void Awake()
        {
            Init();
        }
        private void Init()
        {
            if (_isInit) return;
            _showItemInfoUI = GetComponentsInChildren<IShowItemInfoUI>(true);
            _isInit = true;
        }
        public override void setData(SlotInventory data)
        {
            
            Init();
            canvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
            canvasGroup.alpha = data.Preview ? 0.5f : 1f;
            foreach (var showInfo in _showItemInfoUI)
            {
                if (showInfo.IsCanShowItem(data))
                {
                    showInfo.setData(data);
                    showInfo.Show();
                }
                else
                {
                    showInfo.Hide();
                }
            }
            
            
            /*base.setData(data);
            var itemData = (data.dataExtend as ItemInstance);
            GetComponent<EquipmentUIShow>().SetData(new EquipmentInfoUI()
            {
                equipmentItem = Data.GetItem() as CharacterEquipmentItem,
                level = itemData?.Level ?? 0,
                mode = EquipmentInfoShowMode.Inventory,
                isEquip = itemData?.IsEquip ?? false,
                rarity = itemData?.ItemRarity,
                empty = Data.Empty,
                canMerge = false,
                preview = Data.Preview
            });*/
            return;
            container.ShowBool(data != null && !data.Empty);
            if (container.IsActive)
            {
                if (!string.IsNullOrEmpty(data.item))
                {
                    var item = data.GetItem<CharacterEquipmentItem>();
                    if (iconSlotType)
                    {
                        iconSlotType?.gameObject.SetActive(true);
                        if (item is CharacterEquipmentItem itemE)
                        {
                            iconSlotType.sprite = itemE.characterEquipmentSlot.Icon;
                        }
                    }

                    if (equipped)
                    {
                        equipped.gameObject.SetActive(data.dataExtend?.IsEquip ?? false);
                    }

                    icon.sprite = item.Icon;
                    if (randomLayer)
                        randomLayer?.gameObject.SetActive(false);
                    icon.gameObject.SetActive(true);
                }
                else
                {
                    if (equipped)
                        equipped.gameObject.SetActive(false);
                    icon.gameObject.SetActive(false);
                    if (randomLayer)
                        randomLayer.gameObject.SetActive(true);
                    if (iconSlotType)
                        iconSlotType.gameObject.SetActive(false);
                }


                levelWeapon.text = $"Lv.{data.dataExtend.Level.ToString()}";
                // foreach (var rankGraphic in rankGraphics)
                // {
                //     rankGraphic.setFrameIndex(data.dataExtend.Rank);
                // }
            }

            highlightPlayer?.StopFeedbacks();
        }

        public void HighLightResult()
        {
            highlightPlayer?.PlayFeedbacks();
        }

        public void AnimationMerge(Transform pos, System.Action complete)
        {
            var sequence = Sequence.Create();
            sequence.ChainCallback(() =>
            {
                Tween.PunchLocalPosition(container.transform,
                    strength: new Vector3(10, 10, 0) * (Random.Range(0, 2) == 0 ? -1 : 1),
                    frequency: Random.Range(10, 20),
                    duration: 1);
                Tween.PunchLocalRotation(container.transform,
                    new Vector3(0, 0, Random.Range(10, 20)) * (Random.Range(0, 2) == 0 ? -1 : 1), 1);
            });
            sequence.Chain(Tween.Delay(0.8f));

            sequence.Chain(Tween.Position(transform, pos.transform.position, 0.5f, Ease.InBack));
            sequence.Group(Tween.LocalScale(transform, 0.5f, 0.4f));
            sequence.ChainCallback(complete);
        }
    }
}