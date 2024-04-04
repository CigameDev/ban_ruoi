using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestSkin : MonoBehaviour
{
    private SkeletonAnimation skeAnim;

    [SpineSkin] public List<string> skinNames;
    private int id = 0;
    private void Awake()
    {
        skeAnim = GetComponent<SkeletonAnimation>();
    }
    private void Start()
    {
        SetSKin(id);
    }
    private void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            id++;
            if(id >= skinNames.Count)
            {
                id = 0;
            }
            SetSKin(id);
        }    
    }

    private void SetSKin(int id)
    {
        skeAnim.skeleton.SetSkin(skinNames[id]);
        skeAnim.skeleton.SetSlotsToSetupPose();
        skeAnim.state.Apply(skeAnim.skeleton);
    }    
}
