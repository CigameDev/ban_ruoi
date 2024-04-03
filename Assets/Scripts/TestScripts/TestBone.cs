using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using System;
using SpaceShip.Utils;

public class TestBone : MonoBehaviour
{
    [SerializeField] Transform Aircraft;

    [SerializeField] Transform plane;
    [SerializeField]BoneFollower boneFollower;
    [SerializeField] Rigidbody2D rbPlayer;

    [SpineAnimation] public string moveIn;
    [SpineAnimation] public string moveOut;
    [SpineAnimation] public string upgrade;
    private SkeletonAnimation ske;
    private Spine.AnimationState skeState;



    private void Start()
    {
        ske = GetComponent<SkeletonAnimation>();
        skeState = ske.AnimationState;

        PlayAnim();

    }

    private void MoveIn_Complete(TrackEntry trackEntry)
    {
        boneFollower.enabled = false;
        rbPlayer.velocity = Vector3.zero;
        PlayAnimUpgrade();
    }

    private void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
           PlayAnim();
            boneFollower.enabled=true;
        }
    }

    private void PlayAnim()
    {
        skeState.ClearTrack(0);
        var trackEntry = skeState.SetAnimation(0, moveIn, false);
        trackEntry.Complete += MoveIn_Complete;
    }    

    private void PlayAnimUpgrade()
    {
        skeState.ClearTrack(0);
        var trackEntry = skeState.SetAnimation(0, upgrade, false);
        trackEntry = skeState.AddAnimation(0, moveOut, false, 0f);
    }
}
