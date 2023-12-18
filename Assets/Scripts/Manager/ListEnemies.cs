using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ListEnemies", menuName = "Game02/ListEnemies", order = 1)]
public class ListEnemies : ScriptableObject
{
    public List<EnemyData> enemies;
}
