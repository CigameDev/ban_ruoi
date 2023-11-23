using BehaviorDesigner.Runtime.Tasks;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunAnimationAction : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState animState;
    public string animName;
    private bool isAnimFinish;

    public void Awake()
    {
        animState = skeletonAnimation.AnimationState;
    }

    public void Start()
    {
        var listAnimations = skeletonAnimation.skeleton.Data.Animations;
        var anim = listAnimations.Find(a => a.Name.Contains(animName));
        if (anim == null)
        {
            isAnimFinish = true;
            return;
        }
        var actionTrack = animState.SetAnimation(0, animName, false);
        actionTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };
        animState.AddAnimation(0, $"Idle_11", true, anim.Duration);
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
