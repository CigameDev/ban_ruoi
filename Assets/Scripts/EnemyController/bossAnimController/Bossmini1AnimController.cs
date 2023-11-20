using com.ootii.Messages;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bossmini1AnimController : Boss1AnimController
{
    [SerializeField] private Transform wing1Left;
    [SerializeField] private Transform wing2Left;
    [SerializeField] private Transform wing1Right;
    [SerializeField] private Transform wing2Right;

    public override void OnPreShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var id = atkPartern.id;
        if(id != 2) {
            base.OnPreShooting(message);
        } else
        {
            var phase = (int)atkPartern.phase;
            var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Pre"));
            if (anim != null)
            {
                var preTrack = animState.SetAnimation(0, anim.Name, false);
                animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
                preTrack.End += delegate (TrackEntry entry)
                {
                    MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_TARGET_SHOOTING, atkPartern, 0f);
                };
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
        } else
        {
            var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Target"));
            var targetTrack = animState.SetAnimation(0, anim.Name, true);
        }
    }
}
