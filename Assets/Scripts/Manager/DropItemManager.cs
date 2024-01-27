using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemManager : MonoBehaviour
{
    public DropItems_SO dropItems_SO;
    public DropItems_Rate_Level_SO dropItems_Rate_Level_SO;

    public static DropItemManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SpawnItem()
    {
        
    }
}
