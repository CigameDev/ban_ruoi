using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.Serialization;

public class RunAnimationAction : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState animState;
    public string animName;
    public float timeScale = 1;
    public string eventShoot = "Shoot";
    public float duration;
    public bool loop;
    public bool waitDurationEnd;
    public bool hasAimingPhase;
    private bool isAnimFinish;
    [Header("Shared Variable")]
    public SharedFloat atkDuration;
    public SharedInt phaseId;
    
    public SharedBool shooting;
    private bool isShooting;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        isShooting = false;
        animState = skeletonAnimation.AnimationState;
        animState.Event += HandleAnimationStateEvent;
        var listAnimations = skeletonAnimation.skeleton.Data.Animations;
        var anim = listAnimations.Find(a => a.Name.Contains(animName));

        if (anim == null)
        {
            isAnimFinish = true;
            return;
        }
        atkDuration.SetValue(duration);
        duration = Mathf.Max(duration, anim.Duration);
       
        var actionTrack = animState.SetAnimation(0, animName, loop);
        actionTrack.TimeScale = timeScale;
        /*actionTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };*/
        var timeToIdle = Mathf.Min(duration, anim.Duration);
        if (loop || waitDurationEnd) timeToIdle = duration;
        var idleAnim = listAnimations.Find(a => a.Name.Contains($"Idle_{phaseId}1"));
        if (idleAnim != null)
        {  
            animState.AddAnimation(0, $"Idle_{phaseId}1", true, timeToIdle);
        }

        StartCoroutine(ActionFinish());
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            isAnimFinish = false;
            animState.Event -= HandleAnimationStateEvent;
            StopCoroutine(ActionFinish());
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    public virtual void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        if (isShooting) return;
        //Debug.Log("Event fired! " + e.Data.Name);
        bool eventMatch = string.Equals(e.Data.Name, eventShoot, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        //bool eventMatch = (eventData == e.Data.Nam); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch)
        {
            isShooting = true;
            shooting.SetValue(true);
            
            if (hasAimingPhase)
            {
                bossController.StartShotAfterAim();
            }
            else
            {
                bossController.StartShot();
            }
        }
    }

    private IEnumerator ActionFinish()
    {
        yield return new WaitForSeconds(duration);
        isAnimFinish = true;
    }
}
