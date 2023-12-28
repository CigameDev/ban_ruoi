using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStatComponent : MonoBehaviour
{
    public List<StatType> listStats;

    public EnemyController enemy;

    public PlayerController player;



    protected Dictionary<int, CharacterStat> stats = new();



    private void Awake()
    {
        foreach(StatType statType in listStats)
        {
            stats[(int)statType] = new CharacterStat();
        }
    }

    private void OnEnable()
    {
        if(enemy != null)
        {
            enemy.actionSpawned += ApplySpawnedBuff;
        }
    }

    private void OnDisable()
    {
        
    }

    private void ApplySpawnedBuff()
    {

    }
}
