using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinePsywaveMB02 : MonoBehaviour
{
    private SkeletonAnimation ske;
    [SpineAnimation] public string anim;
    private void Awake()
    {
        ske = GetComponent<SkeletonAnimation>();
    }

    private void OnEnable()
    {
        ske.AnimationState.ClearTrack(0);
        ske.AnimationState.SetAnimation(0, anim, false);
    }
}
