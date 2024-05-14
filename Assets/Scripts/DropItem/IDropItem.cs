using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using ScriptableObjectArchitecture;

public interface IDropItemCondition
{
    public void Init(DropItemConfig dropItem);

    public bool CheckCanDrop();

    public IDropItemCondition Clone();
}


[Serializable]
public class DropItemCondition<T> : IDropItemCondition where T : DropItemCondition<T>, new()
{
    public DropItemConfig dropItemConfig;

    public virtual void Init(DropItemConfig dropItem)
    {
        dropItemConfig = dropItem;

        GameObject newGO = new GameObject(GetType().Name);
        newGO.transform.parent = DropItemManager.Instance.transform;
        newGO.transform.localPosition = Vector3.zero;
        newGO.transform.localRotation = Quaternion.identity;
    }

    public virtual IDropItemCondition Clone()
    {
        var clone = new T();
        clone.dropItemConfig = (DropItemConfig)Sirenix.Serialization.SerializationUtility.CreateCopy(dropItemConfig);
        return clone;
    }

    public virtual bool CheckCanDrop()
    {
        return false;
    }
}

[Serializable]

public class DropItemByWave: DropItemCondition<DropItemByWave>
{
    public List<int> listWaves;
    public int[] listNumbersMustDrop;
    public ReDropCounterVariable dropCounter;
    private int curIndex;
    private int target;
    private Dictionary<int, int> dictEnemyCountInWaves = new();

    public override void Init(DropItemConfig dropItem)
    {
        base.Init(dropItem);
        
    }

    public override bool CheckCanDrop()
    {
        dropCounter.UpdateCounter();
        var curWave = Manager.Instance.saveData.waveId;
        int enemyCount = 0;
        if (curIndex == 0 && PlaneController.Instance != null)
        {
            var curPlaneLevel = PlaneController.Instance.mainShotLevel.Value;
            curIndex = (curPlaneLevel > 1)?curPlaneLevel:0;
        }
        if (!dictEnemyCountInWaves.ContainsKey(curWave))
        {
            enemyCount = GenEnemy.Instance.GetEnemiesCountInWave(curWave);
            dictEnemyCountInWaves.Add(curWave, enemyCount);
        } else
        {
            enemyCount = dictEnemyCountInWaves[curWave];
        }
        if (curIndex < listWaves.Count && listWaves[curIndex] <= curWave)
        {
            if (dropCounter.GetCounter() == 0)
            {
                dropCounter.SetAllowCount(true);
                target = listNumbersMustDrop[UnityEngine.Random.Range(0, listNumbersMustDrop.Length)];
                if (target > enemyCount) target = 0;
            }

            if(dropCounter.GetCounter() == target)
            {
                curIndex++;
                dropCounter.ResetCounter();
                return true;
            }
            return false;
        } else
        {
            dropCounter.ResetCounter();
            return false;
        }
    }

    public override IDropItemCondition Clone()
    {
        var clone = (DropItemByWave)base.Clone();
        clone.listWaves = listWaves;
        clone.curIndex = curIndex;
        clone.dropCounter = dropCounter;
        clone.listNumbersMustDrop = listNumbersMustDrop;
        return clone;
    }
}

