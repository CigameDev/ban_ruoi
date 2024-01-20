using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.Serialization;
using SpaceShip.Core;

public class RunAnimationAction : Action
{
    public BossController bossController;
    public BossController BossController
    {
        get
        {
            if (bossController == null)
            {
                bossController =this.GetComponent<BossController>();
            }

            return bossController;
        }
    }
    public SkeletonAnimation skeletonAnimation;

    public SkeletonAnimation SkeletonAnimation
    {
        get
        {
            if (skeletonAnimation == null)
            {
                skeletonAnimation = BossController.GetComponent<EnemyController>()?.skeletonAnimation;
            }

            return skeletonAnimation;
        }
    }
    public Spine.AnimationState animState;
    public string animName;
    public string animNameNext;
    public float timeScale = 1;
    public string eventShoot = "Shoot";
    public float duration;
    public bool loop;
    public bool waitDurationEnd;
    public bool hasAimingPhase;
    public bool disableIdle;
    private bool isAnimFinish;
    [Header("Shared Variable")]
    public SharedFloat atkDuration;
    public SharedInt phaseId;
    
    public SharedBool shooting;
    private bool isShooting;
    public bool shotToPos;
    public SharedVector2 targetShotPos;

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
        animState = SkeletonAnimation.AnimationState;
        animState.Event += HandleAnimationStateEvent;
        var listAnimations = SkeletonAnimation.skeleton.Data.Animations;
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
        var timeToStop = Mathf.Max(duration, anim.Duration);
        if (loop || waitDurationEnd) timeToStop = duration;
        var idleAnim = listAnimations.Find(a => a.Name.Contains($"Idle_{phaseId}1"));
        if (idleAnim != null && !disableIdle)
        {
            animState.AddAnimation(0, $"Idle_{phaseId}1", true, 0);
        }

        if (!string.IsNullOrEmpty(animNameNext))
        {
            var animNext = listAnimations.Find(a => a.Name.Contains(animNameNext));
            if(animNext != null) animState.AddAnimation(0, animNext, true, 0);
        }
        if (!string.IsNullOrEmpty(animNameNext))
        {
            var animNext = listAnimations.Find(a => a.Name.Contains(animNameNext));
            if (animNext != null) animState.AddAnimation(0, animNext, true, 0);
        }

        StartCoroutine(ActionFinish(timeToStop));
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            isAnimFinish = false;
            animState.Event -= HandleAnimationStateEvent;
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
            foreach (var shot in  bossController.curShotCtrl._ShotList)
            {
                if(shot._ShotObj is IReceiveTarget receiveTarget)
                {
                    receiveTarget.SetTarget((Vector2)targetShotPos.GetValue());
                }
            }
            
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

    private IEnumerator ActionFinish(float timeToStop)
    {
        yield return new WaitForSeconds(timeToStop);
        isAnimFinish = true;
    }
}
