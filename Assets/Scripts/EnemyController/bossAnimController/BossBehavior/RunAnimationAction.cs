using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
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
    public string eventShoot = "Shoot";

    private bool isAnimFinish;
    [Header("Shared Variable")]
    public SharedFloat atkDuration;
    public SharedInt phaseId;
    public float duration;

    public SharedBool shooting;

    public override void OnAwake()
    {
        
    }

    public override void OnStart()
    {
        animState = skeletonAnimation.AnimationState;
        animState.Event += HandleAnimationStateEvent;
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
        animState.AddAnimation(0, $"Idle_{phaseId}1", true, anim.Duration);
        atkDuration.SetValue(duration);
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            isAnimFinish = false;
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    public virtual void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        //Debug.Log("Event fired! " + e.Data.Name);
        bool eventMatch = string.Equals(e.Data.Name, eventShoot, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        //bool eventMatch = (eventData == e.Data.Nam); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch)
        {
            shooting.SetValue(true);
        }
    }
}
