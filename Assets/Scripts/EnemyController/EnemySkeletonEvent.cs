using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeletonEvent : MonoBehaviour
{
    public GameObject enemyObj;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void AfterDestroyed()
    {
        enemyObj.Recycle();
    }
}
