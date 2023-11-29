using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ListTraps", menuName = "Game02/ListTraps")]
public class ListTraps : ScriptableObject
{
    public List<TrapData> listTrapData;

    public GameObject GetTrapById(int id)
    {
        return listTrapData[id].prefabTrap;
    }    
}


