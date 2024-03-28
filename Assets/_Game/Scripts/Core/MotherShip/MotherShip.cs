using com.ootii.Messages;
using DG.Tweening;
using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class MotherShip : MonoBehaviour
	{
        private SkeletonAnimation skeAnim;
        private Spine.AnimationState skeState;
        private Transform player;
        private Vector3 landingPoint;
        private Bone boneCraft;
        private Vector3 startPosition;
        [SpineBone] public string bone;
        [SpineAnimation] public string moveIn;
        [SpineAnimation] public string moveOut;
        [SpineAnimation] public string upgradePlane;
        
        [SerializeField] Transform aircraftTransform;
        private void Start()
        {
            MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
            skeAnim = GetComponentInChildren<SkeletonAnimation>();
            skeState = skeAnim.AnimationState;

            boneCraft = skeAnim.skeleton.FindBone(bone);
           
            landingPoint = aircraftTransform.position;

            player = UIManager.Instance.player.transform;

            startPosition = transform.position;
        }

        private void OnWaveMotherShip(IMessage rMessage)
        {
            PlaneMoveToLandingPoint();
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
        }

        private void MoveIn()
        {
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, moveIn, false);
            trackEntry.Complete += MoveIn_Complete;
        }

        private void MoveIn_Complete(TrackEntry trackEntry)
        {
            MoveOut();
        }

        private void MoveOut()
        {
            player.parent = null;
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, upgradePlane, false);
            trackEntry = skeState.AddAnimation(0,moveOut, false,0);

            trackEntry.Complete += MoveOut_Complete;
        }

        private void MoveOut_Complete(TrackEntry trackEntry)
        {
            player.DOScale(1f, 1f);
            transform.position = startPosition;
            MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 2f);
            GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
        }

        private void PlaneMoveToLandingPoint()
        {
            //player.DOMove(landingPoint, 2f).SetEase(Ease.InOutSine).OnComplete(() =>
            player.DOMove(aircraftTransform.position, 2f).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                player.parent = aircraftTransform;
                player.localPosition = Vector3.zero;
                //player.localPosition = new Vector3(0f,0.69f,0f);
                Invoke(nameof(MoveIn), 0.5f);
            });
        }    
    }
	
}