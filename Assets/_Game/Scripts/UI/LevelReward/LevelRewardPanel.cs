using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Equipment;
using Spine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MaxSdkBase;

namespace SpaceShip.UI
{
	
	public class LevelRewardPanel : MonoBehaviour
	{
        [SerializeField] LevelRewardConfigVariable levelRewardConfigVariable;
        [SerializeField] GameObject holder;
        [SerializeField] Transform showContent;

        [SerializeField] GameObject rewardSlotUIPrefab;
        [SerializeField] GameObject ClickToClose;
        private List<RewardSlotUI> rewardSlotUIs = new();

        [SerializeField] 

        private List<IReward> rewards = new List<IReward>();
        
        private void OnEnable()
        {
            TestReward();
            SetupReward();
        }

      
        private void SetupReward()
        {
            holder.SetActive(true);
            DestroyRewardSlotUI();

            List<IReward> newRewards = GetRewardsExtrack();
            for(int i =0;i< newRewards.Count;i++)
            {
                if (newRewards[i] is ItemInventoryReward inven)
                {
                    var obj = Instantiate(rewardSlotUIPrefab,showContent);
                    obj.SetActive(true);
                    RewardSlotUI itemUI = obj.GetComponent<RewardSlotUI>();
                    rewardSlotUIs.Add(itemUI);

                    if(inven.item is CharacterEquipmentItem equi)
                    {
                        SlotInventory slot = new SlotInventory();
                        ItemInventoryReward rw = newRewards[i] as ItemInventoryReward;
                        SlotInventory slotInventory = new SlotInventory()
                        {
                            item = rw.item.ID,
                            category = rw.item.category.ID,
                            dataExtend = rw.extendData,
                            quantity = 1,
                            Empty = true,
                        };
                        slot = slotInventory;

                        itemUI.equipmentUIShow.gameObject.SetActive(true);
                        itemUI.visualItem.gameObject.SetActive(false);

                        if (slot != null)
                        {
                            itemUI.ShowEquipment(slot);
                        }

                    }    
                    else
                    {
                        //base item thong thuong
                        itemUI.visualItem.gameObject.SetActive(true);
                        itemUI.equipmentUIShow.gameObject.SetActive(false);

                        if (inven != null)
                        {
                            itemUI.ShowBaseItem(inven);
                        }    
                    }    
                }    
            }

            StartCoroutine(IEDisplayReward());
        }    

        public void SetReward(List<IReward> rewards)
        {
            this.rewards = rewards;
        }    

        private List<IReward> GetRewardsExtrack()
        {
            List<IReward> newRewards = new();
            for(int i =0;i< rewards.Count;i++)
            {
                if (rewards[i] is ItemInventoryReward )
                {
                    newRewards.Add(rewards[i]);
                }    
                else if (rewards[i] is PackageReward packageReward)
                {
                    var extracksReward = packageReward.ExtractRewards();
                    if(extracksReward != null && extracksReward.Count > 0)
                    {
                        foreach(IReward reward in extracksReward)
                        {
                            newRewards.Add(reward);
                        }    
                    }    
                }    
            }
            return newRewards;
        }    
        
        private void TestReward()
        {
            int r = UnityEngine.Random.Range(0, levelRewardConfigVariable.Value.levelRewardSlots.Count);
            rewards = levelRewardConfigVariable.Value.levelRewardSlots[r].rewards.ToList();
        }    

        public void DestroyRewardSlotUI()
        {
            for(int i =0; i< rewardSlotUIs.Count;i++)
            {
                Destroy(rewardSlotUIs[i].gameObject);
            }
            rewardSlotUIs.Clear();
        }    
        private IEnumerator IEDisplayReward()
        {
            yield return new WaitForSeconds(0.3f);

            for(int i =0;i< rewardSlotUIs.Count;i++)
            {
                rewardSlotUIs[i].show();
                yield return new WaitForSeconds(0.2f);
            }

            ClickToClose.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            ClickToClose.gameObject.SetActive(false);
        }
    }
	
}