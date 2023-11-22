using com.ootii.Messages;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bossmini1AnimController : Boss1AnimController
{
    [SerializeField] public Transform wing1Left;
    [SerializeField] public Transform wing2Left;
    [SerializeField] public Transform wing1Right;
    [SerializeField] public Transform wing2Right;

    private BossAtkPartern curAtkPartern;

    private int atkCount = 1;
    private int maxAtkCount = 3;

    public override void OnPreShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var id = atkPartern.id;
        
        if (id != 2) {
            base.OnPreShooting(message);
            return;
        } else
        {
            var phase = (int)atkPartern.phase;
            var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Pre"));
            if (anim != null)
            {
                var preTrack = animState.SetAnimation(0, anim.Name, false);
                animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
                MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_TARGET_SHOOTING, atkPartern, anim.Duration);
            }
        }
    }

    public override void OnTargetShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        if(id != 2)
        {
            base.OnTargetShooting(message);
            return;
        } else
        {
            var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Target_{atkCount}"));
            var targetTrack = animState.SetAnimation(0, anim.Name, true);
            bossController.StartShot();
            StartCoroutine(StartWingSword(atkPartern));
        }
    }

    public override void OnStartShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        curAtkPartern = atkPartern;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        if (id != 2)
        {
            base.OnStartShooting(message);
            return;
        }
        else
        {
            var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Action_{atkCount}"));
            
            var actionTrack = animState.SetAnimation(0, anim.Name, false);
            
            actionTrack.End += delegate (TrackEntry entry)
            {                
                if(atkCount == 2)
                {
                    MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_TARGET_SHOOTING, atkPartern, 0f);
                    MessageDispatcher.SendMessage(EventsMessages.ON_WING_2_START, 0f);
                }
                
            };
            if(atkCount == 1) animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
            
            
        }
    }

    private IEnumerator StartWingSword(BossAtkPartern atkPartern)
    {
        yield return new WaitForSeconds(1.5f);
        MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, atkPartern, 0f);
    }

    private IEnumerator EndWingSword()
    {
        yield return new WaitForSeconds(1f);
        MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_END_SHOOTING, curAtkPartern, 0f);
    }

    public override void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        base.HandleAnimationStateEvent(trackEntry, e);
        bool eventMatch1 = string.Equals(e.Data.Name, eventName+"_"+ atkCount, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        //bool eventMatch = (eventData == e.Data.Nam); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch1)
        {
            bossController.StartShotAfterAim();
            atkCount++;
            if (atkCount >= maxAtkCount)
            {
                atkCount = 1;
                StartCoroutine(EndWingSword());
            }
        }
    }
}
