using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;

public class RunAnimationPre : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState animState;
    public Spine.ExposedList<Spine.Animation> listAnimations;

    public void Awake()
    {
        listAnimations = skeletonAnimation.skeleton.Data.Animations;
        animState = skeletonAnimation.AnimationState;
    }
    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        var anim = listAnimations.Find(a => a.Name.Contains($"11_Action"));
        if (anim != null)
        {
            var actionTrack = animState.SetAnimation(0, anim.Name, false);
            animState.AddAnimation(0, $"Idle_11", true, anim.Duration);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
