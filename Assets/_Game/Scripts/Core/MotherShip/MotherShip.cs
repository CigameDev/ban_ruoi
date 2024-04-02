using com.ootii.Messages;
using DG.Tweening;
using MoreMountains.Tools;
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
        private Transform playerTransform;
        private PlaneController plane;
        private Vector3 landingPoint;
        private Bone boneCraft;
        private Vector3 startPosition;
        private Renderer ren;
        [SpineBone] public string bone;
        [SpineAnimation] public string moveIn;
        [SpineAnimation] public string moveOut;
        [SpineAnimation] public string upgradePlane;
        
        [SerializeField] Transform aircraftTransform;

        private float _timeScale =1f;
        private void Start()
        {
            MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
            MessageDispatcher.AddListener(EventsMessages.MOTHERSHIP_MOVEOUT, OnMoveOut);
            skeAnim = GetComponentInChildren<SkeletonAnimation>();
            skeState = skeAnim.AnimationState;
            ren = skeAnim.GetComponent<Renderer>();

            boneCraft = skeAnim.skeleton.FindBone(bone);
           
            landingPoint = aircraftTransform.position;

            playerTransform = UIManager.Instance.player.transform;

            plane = playerTransform.GetComponent<PlaneController>();

            startPosition = transform.position;

            if(DataPlayer.alldata.firstTimeMotherSip == true)
            {
                _timeScale = 1f;
            }    
            else
            {
                _timeScale = GameConst.TIMESCALE_MOTHERSHIP_FAST;
            }    
        }

        private void OnMoveOut(IMessage rMessage)
        {
            MoveOut();
        }

        private void OnWaveMotherShip(IMessage rMessage)
        {
            PlaneMoveToLandingPoint();
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
            MessageDispatcher.RemoveListener(EventsMessages.MOTHERSHIP_MOVEOUT, OnMoveOut);
        }

        private void MoveIn()
        {
            ren.sortingOrder = 1;
            Invoke(nameof(ReduceOrderInlayer), 3f/_timeScale);
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, moveIn, false);
            trackEntry.TimeScale = _timeScale;
            trackEntry.Complete += MoveIn_Complete;
        }

        private void MoveIn_Complete(TrackEntry trackEntry)
        {
            UIManager.Instance.ShowMotherShipPanel();
        }

        private void MoveOut()
        {
            playerTransform.parent = null;
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, upgradePlane, false);
            trackEntry.TimeScale = _timeScale;
            trackEntry = skeState.AddAnimation(0,moveOut, false,0);
            trackEntry.TimeScale = _timeScale;
            plane.SetAnimUpgrade();

            trackEntry.Complete += MoveOut_Complete;
        }

        private void MoveOut_Complete(TrackEntry trackEntry)
        {
            playerTransform.DOScale(1f, 1f);
            transform.position = startPosition;
            MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 2f);
            GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
            plane.ShowExhaust(true);
            plane.ShowHealthbar(true);
            plane.SetShoot(true);

            DataPlayer.alldata.firstTimeMotherSip = false;
            DataPlayer.SaveData();
        }

        private void PlaneMoveToLandingPoint()
        {

            MMEventManager.TriggerEvent(new CommandAbilityAction() { active = false });//tat effect ability
            UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();


            Vector3 offset = new Vector3(0, -0.69f, 0f); //hard code :((
            playerTransform.parent = aircraftTransform;
            Quaternion rotation = aircraftTransform.localRotation;// (0,-0.69f,0) => (0.69f,0,0)
            Vector3 target = rotation * offset;

            playerTransform.DOLocalMove(target, 2f/_timeScale).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                Invoke(nameof(MoveIn), 0.5f);
                plane.ShowExhaust(false);
                plane.ShowHealthbar(false);
                plane.SetShoot(false);
            });
        }    

        private void ReduceOrderInlayer()
        {
            ren.sortingOrder = -1;
        }    
    }
	
}