using Game02ToolEditor;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DropItemManager : MonoBehaviour
{
    public DropItems_SO dropItems_SO;
    public DropItems_Rate_Level_SO dropItems_Rate_Level_SO;

    private System.Random rand = new();
    public static DropItemManager Instance { get; private set; }

    public List<DropItemConditionInstance> listDropItemConditionInstance = new();

    //public Dictionary<string, >

    public GameObject itemDropPrefab;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SpawnItem(EnemyData enemyData, Vector3 position)
    {
        var level = MapManager.Instance.GetCurrentMapIndex();
        double min = 0;
        double max = 1f;

        var dropRateByLevel = dropItems_Rate_Level_SO.listItemRateByLevel.Find(i => i.level == level);
        if (dropRateByLevel == null)
        {
            dropRateByLevel = dropItems_Rate_Level_SO.listItemRateByLevel[0];
        }
        foreach (DropItemConfig dropItembyLevel in dropRateByLevel.listDropItemConfig)
        {
            var dropItemObj = dropItems_SO.listDropItems.Find(item => item.item.name == dropItembyLevel.item.name);
            if (dropItemObj == null) continue;
            var rateByEnemyRank = dropItemObj.dropItemRates.Find(rate => rate.enemyRank == enemyData.enemyRank);
            if (rateByEnemyRank == null) continue;
            double randomRate = rand.NextDouble() * (max - min) + min;
            var rate = dropItembyLevel.rate * rateByEnemyRank.multiple;
            if(dropItembyLevel.numberEnemyMustDrop != 0)
            {
                //Debug.Log($"currentEnemyDie {Manager.Instance.currentEnemyDie} {dropItembyLevel.numberEnemyMustDrop} {Manager.Instance.currentEnemyDie % dropItembyLevel.numberEnemyMustDrop}");
            }
            ApplyDropItem(dropItembyLevel, dropItemObj.item, position);
            if (randomRate <= rate || (dropItembyLevel.numberEnemyMustDrop != 0 && Manager.Instance.currentEnemyDie % dropItembyLevel.numberEnemyMustDrop == 0) || (dropItembyLevel.numberEnemyFirstDrop > 0 && Manager.Instance.currentEnemyDie == dropItembyLevel.numberEnemyFirstDrop))
            {
                SpawnObj(dropItembyLevel, dropItemObj.item, position);
            }
            if(dropItembyLevel.redropCounter != null)
            {
                dropItembyLevel.redropCounter.UpdateCounter();
                if(dropItembyLevel.redropCounter.GetAllowCounter() && dropItembyLevel.redropCounter.GetCounter() % dropItembyLevel.numberEnemyReDrop == 0)
                {
                    SpawnObj(dropItembyLevel, dropItemObj.item, position); 
                    dropItembyLevel.redropCounter.ResetCounter();
                }
            }
        }
    }

    private void SpawnObj(DropItemConfig itemConfig, EffectItem item, Vector3 position)
    {
        var itemValue = Random.Range(itemConfig.amountMin, itemConfig.amountMax);
        var itemNumb = Mathf.FloorToInt(itemValue/itemConfig.basisAmount);
        for (var i = 0; i < itemNumb; i++)
        {
            var icon = item.GetIcon(0);
            var itemObj = itemDropPrefab.Spawn(null, position);
            if (itemObj.TryGetComponent(out ItemDrop itemDrop))
            {
                itemDrop.UpdateItemData(item);
                itemDrop.UpdateIcon(icon);
                itemDrop.dropItemConfig = itemConfig;
                itemDrop.UpdatePosition();
            }
        }
    }

    public void ApplyDropItem(DropItemConfig dropItemConfig, EffectItem item, Vector3 position)
    {
        var canDrop = false;
        if (dropItemConfig.dropItemCondition == null) return;
        var findExists = listDropItemConditionInstance.FirstOrDefault(x => x.dropItemConfig == dropItemConfig);
        
        if (findExists != null)
        {
            canDrop = findExists.dropItemController.CheckCanDrop();
            findExists.active = true;
            if(canDrop) SpawnObj(dropItemConfig, item, position);
            return;
        }

        listDropItemConditionInstance.Add(new DropItemConditionInstance()
        {
            dropItemController = dropItemConfig.dropItemCondition.Clone(),
            dropItemConfig = dropItemConfig
        });
        var dropItemIns = listDropItemConditionInstance[^1];
        dropItemIns.dropItemController.Init(dropItemConfig);
        dropItemIns.active = true;
        canDrop = dropItemIns.dropItemController.CheckCanDrop();
        if (canDrop) SpawnObj(dropItemConfig, item, position);
    }
}

[System.Serializable]
public class DropItemConditionInstance
{
    [SerializeReference] public IDropItemCondition dropItemController;
    public DropItemConfig dropItemConfig;
    public bool active;
}
