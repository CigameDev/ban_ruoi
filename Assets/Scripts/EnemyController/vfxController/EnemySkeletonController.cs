using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeletonController : MonoBehaviour
{
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private SkeletonAnimation[] listSkeletons;

    // Start is called before the first frame update
    void Start()
    {
        if(listSkeletons == null || listSkeletons.Length <= 0)
            listSkeletons = gameObject.GetComponentsInChildren<SkeletonAnimation>();
    }

    public void UpdateSkeletonAnimation(int index)
    {
        enemyController.skeletonAnimation = listSkeletons[index];
    }
}
