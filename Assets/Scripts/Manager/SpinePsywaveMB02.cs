using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinePsywaveMB02 : MonoBehaviour
{
    private SkeletonAnimation ske;
    private Spine.AnimationState skeState;
    [SpineAnimation] public string anim;
    private void Awake()
    {
        ske = GetComponent<SkeletonAnimation>();
        skeState = ske.AnimationState;

    }

    private void OnEnable()
    {
        var trackIndex = skeState.SetAnimation(0, anim, false);
        //skeState.SetEmptyAnimation(0, 0);
        //skeState.AddAnimation(0,anim, false, 0);

    }
}
