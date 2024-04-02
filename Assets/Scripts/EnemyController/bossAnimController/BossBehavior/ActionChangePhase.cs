using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class ActionChangePhase : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState animState;

    public PhaseName startPhase;
    public float timeScale = 1;
    public bool skipAnim;
    public SharedBool canMove;
    public SharedInt phaseId;
    public SharedBool phaseChanging;
    
    private bool isAnimFinish;
    
    public override void OnAwake()
    {

    }

    public override void OnStart()
    {
        phaseChanging.SetValue(true);
        var nextPhaseId = (int)phaseId.GetValue() + 1;
        phaseId.SetValue(nextPhaseId);
        if(skipAnim)
        {
            isAnimFinish = true;
            return;
        }
        animState = skeletonAnimation.AnimationState;
        var animName = "Level_Up";
        var listAnimations = skeletonAnimation.skeleton.Data.Animations;
        var anim = listAnimations.Find(a => a.Name.Contains(animName));

        if (anim == null)
        {
            isAnimFinish = true;
            return;
        }
        var actionTrack = animState.SetAnimation(0, animName, false);
        actionTrack.TimeScale = timeScale;
        
        Debug.Log($"Idle_{(int)phaseId.GetValue()}1");
        animState.AddAnimation(0, $"Idle_{(int)phaseId.GetValue()}1", true, 0);
        actionTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (isAnimFinish)
        {
            isAnimFinish = false;
            phaseChanging.SetValue(false);
            canMove.SetValue(true);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
