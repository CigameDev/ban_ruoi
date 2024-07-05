using SpaceShip.Core;
using SpaceShip.Equipment;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

    public class SupplyBoxPanel : MonoBehaviour
    {
        [SerializeField] private SkeletonGraphic ske;
        [SerializeField] Button claimButton;
        [SerializeField] GameObject equipmentItem;
        [SerializeField] ItemRarityTier commonItem, unCommonItem, rareItem, epicItem;
        [SerializeField] EquipmentUIShow equipmentUIShow;
        [SerializeField] TextMeshProUGUI equipmentName;
        [SerializeField] GameObject titleReward;
        private Spine.AnimationState skeState;
        private SlotInventory slot;
        public SkeletonDataAsset normalBox;
        public SkeletonDataAsset epicBox;

        [SpineAnimation] public string idle;
        [SpineAnimation] public string attack;

        [SpineSkin] public string common, uncommon, rare, epic;
        private void Awake()
        {
            ske = GetComponentInChildren<SkeletonGraphic>();
            skeState = ske.AnimationState;
        }

        private void OnEnable()
        {
            //ske.skeletonDataAsset = epicBox;
            //ske.Initialize(true);
            //skeState = ske.AnimationState;
            //PlayAnim();

            //int r = UnityEngine.Random.Range(0, l.Count);
            //SetSkin(l[r]);
        }

        private void Start()
        {
            claimButton.onClick.AddListener(OnClickClaimButton);
        }

        public void PlayAnim()
        {
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, idle, false);
            skeState.AddAnimation(0, attack, false, 0f);

            Invoke(nameof(ShowEquipment), 3f);
            Invoke(nameof(ShowClaimButton), 3.5f);
            Invoke(nameof(ShowTitleReward), 3.5f);
        }

        public void ShowEquipment()
        {
            equipmentItem.SetActive(true);
            ShowInfoEquipment();
        }
        private void OnClickClaimButton()
        {
            this.gameObject.SetActive(false);
        }
        private void OnDisable()
        {
            titleReward.SetActive(false);
            claimButton.gameObject.SetActive(false);
            equipmentItem.SetActive(false);
            skeState.ClearTrack(0);
        }
        private void ShowClaimButton()
        {
            claimButton.gameObject.SetActive(true);
        }
       
        private void OnDestroy()
        {
            claimButton.onClick.RemoveListener(OnClickClaimButton);
        }
        public void ShowSupplyBox(bool isEpic, SlotInventory slotInventory = null)
        {
            this.gameObject.SetActive(true);
            this.slot = slotInventory;
            if (isEpic)
            {
                ske.skeletonDataAsset = epicBox;
            }
            else
            {
                ske.skeletonDataAsset = normalBox;
            }


            ske.Initialize(true);
            skeState = ske.AnimationState;

            ItemRarityTier itemRarityTier = null;
            if (slotInventory != null)
            {
                ItemInstance i = slotInventory.dataExtend as ItemInstance;
                itemRarityTier = i.ItemRarity.itemRarityTier;
            }
            if (itemRarityTier == commonItem)
            {
                SetSkin(common);
            }
            else if (itemRarityTier == unCommonItem)
            {
                SetSkin(uncommon);
            }
            else if (itemRarityTier == rareItem)
            {
                SetSkin(rare);
            }
            else
            {
                SetSkin(epic);
            }

            PlayAnim();

        }
        private void SetSkin(string skinName)
        {
            ske.Skeleton.SetSkin(skinName);
            ske.Skeleton.SetSlotsToSetupPose();
            ske.AnimationState.Apply(ske.Skeleton);
        }
        private void ShowInfoEquipment()
        {
            if (slot == null) return;
            var itemData = (slot.dataExtend as ItemInstance);
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
               equipmentItem =slot.GetItem()as CharacterEquipmentItem,
               level = itemData?.Level ?? 0,
               mode = EquipmentInfoShowMode.Inventory,
               isEquip = itemData?.IsEquip ?? false,
               rarity = itemData?.ItemRarity,
               empty = false,
            });
        }

        private void ShowTitleReward()
        {
            titleReward.SetActive(true);
            equipmentName.text = slot.GetItem().Name;
        }    
    }

}