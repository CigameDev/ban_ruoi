using SpaceShip.Core;
using SpaceShip.Equipment;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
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
        private ItemInstance itemInstance;
        private Spine.AnimationState skeState;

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
        }

        public void ShowEquipment()
        {
            Debug.Log("Show Equipment");
            equipmentItem.SetActive(true);
            ShowInfoEquipment();
        }
        private void OnClickClaimButton()
        {
            this.gameObject.SetActive(false);
        }
        private void OnDisable()
        {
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
        public void ShowSupplyBox(bool isEpic, ItemInstance itemInstance = null)
        {
            this.gameObject.SetActive(true);
            this.itemInstance = itemInstance;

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
            if(itemInstance != null)
            {
                itemRarityTier = itemInstance.ItemRarity.itemRarityTier;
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
            if (itemInstance == null) return;
           
            equipmentUIShow?.SetData(new EquipmentInfoUI()
            {
                level = itemInstance?.Level ?? 0,
                mode = EquipmentInfoShowMode.Inventory,
                isEquip = itemInstance?.IsEquip ?? false,
                rarity = itemInstance?.ItemRarity,
            }) ;
            
        }
    }

}