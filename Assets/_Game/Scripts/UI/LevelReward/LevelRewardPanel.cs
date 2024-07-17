using ScriptableObjectArchitecture;
using SpaceShip.Core;
using SpaceShip.Data;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
        private Inventory inventory;
        private BaseItem expItem;
        private void Awake()
        {
            inventory = GameDatabase.Instance.playerDataVariable.Value.inventory;
            expItem = GameDatabase.instance.expItem;
        }

        private void Start()
        {
            CheckShowReward();
        }

        private void SetupReward()
        {
            holder.SetActive(true);
            DestroyRewardSlotUI();

            List<IReward> newRewards = GetRewardsExtrack();
            ClaimReward(newRewards);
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
        

        public void DestroyRewardSlotUI()
        {
            if (rewardSlotUIs == null || rewardSlotUIs.Count == 0) return;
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

        private void ClaimReward(List<IReward> rewards)
        {
            foreach(var reward in rewards)
            {
                reward.Claim();
            }
        }
        private void CheckShowReward()
        {
            int curExp = inventory.GetQuantity(expItem);
            int levelPlayer = DataManager.Instance.currency.playerLevel;
            Debug.Log("haha");
            if (curExp >= levelRewardConfigVariable.Value.levelRewardSlots[levelPlayer].expTotal)
            {
                Debug.Log("Chay ngay di");
                rewards = levelRewardConfigVariable.Value.levelRewardSlots[levelPlayer].rewards.ToList();
                SetupReward();
                DataManager.Instance.currency.playerLevel++;
                DataManager.Instance.SaveData();
            }
        }
    }
	
}