using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeletonEvent : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void AfterDestroyed()
    {
        transform.parent.gameObject.Recycle();
    }
}
