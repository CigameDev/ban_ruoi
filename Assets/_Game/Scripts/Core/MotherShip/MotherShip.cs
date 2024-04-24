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
	
	public class MotherShip : MonoBehaviour,MMEventListener<SelectCardEventData>
	{
        private SkeletonAnimation skeAnim;
        private Spine.AnimationState skeState;
        private BoneFollower boneFollower;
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
        private Coroutine coroutineSpawnWelding;
        private void Start()
        {
            MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
            MessageDispatcher.AddListener(EventsMessages.MOTHERSHIP_MOVEOUT, OnUpgrade);
            skeAnim = GetComponentInChildren<SkeletonAnimation>();
            skeState = skeAnim.AnimationState;
            ren = skeAnim.GetComponent<Renderer>();

            boneCraft = skeAnim.skeleton.FindBone(bone);
           
            landingPoint = aircraftTransform.position;

            playerTransform = UIManager.Instance.player.transform;

            plane = playerTransform.GetComponent<PlaneController>();
            boneFollower = playerTransform.GetComponent<BoneFollower>();

            startPosition = transform.position;

            if(DataPlayer.alldata.firstTimeMotherShip == true)
            {
                _timeScale = 1f;
            }    
            else
            {
                _timeScale = GameConst.TIMESCALE_MOTHERSHIP_FAST;
            }    
        }

        private void OnEnable()
        {
            MMEventManager.AddListener(this);
        }

        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
        }

        private void OnUpgrade(IMessage rMessage)
        {
            Upgrade();
        }

        private void OnWaveMotherShip(IMessage rMessage)
        {
            PlaneMoveToLandingPoint();
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
            MessageDispatcher.RemoveListener(EventsMessages.MOTHERSHIP_MOVEOUT, OnUpgrade);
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
            MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_SPEED_BG, 1f, 0.2f);
            plane.ShowExhaust(false);

        }
        private GameObject weldingVfx;
        private void Upgrade()
        {
            if (boneFollower != null)
            {
                boneFollower.enabled = false;
            }
            skeState.ClearTrack(0);
            //weldingVfx = VfxManager.instance.SpawnWeldingVfx(playerTransform.position);
            coroutineSpawnWelding = StartCoroutine(IESpawnWeldingVfx());
            var trackEntry = skeState.SetAnimation(0, upgradePlane, false);
            trackEntry.TimeScale = _timeScale;
            plane.SetAnimUpgrade();
            trackEntry.Complete += Upgrade_Complete;
        }

        private void Upgrade_Complete(TrackEntry trackEntry)
        {
            MoveOut();
            //weldingVfx.Recycle();
            StopCoroutine();
            VfxManager.instance.SpawnFixedVfx(playerTransform.position);
        }

        private void MoveOut()
        {
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, moveOut, false);
            trackEntry.TimeScale = _timeScale;
            trackEntry.Complete += MoveOut_Complete;
        }

        private void MoveOut_Complete(TrackEntry trackEntry)
        {
            transform.position = startPosition;

            plane.ShowExhaust(true);
            plane.ChangeExhaust(2,2f);
            plane.ShowHealthbar(true);

            if(DataPlayer.alldata.firstTimeMotherShip)
            {
                DataPlayer.alldata.firstTimeMotherShip = false;
                DataPlayer.SaveData();
                _timeScale = GameConst.TIMESCALE_MOTHERSHIP_FAST;
            }



            Manager.Instance.UpdateSelectedAbilities((AbilityItem)_selectCardItem.GetSourceData());
            if (GameDatabase.Instance.gameStateVariable.Value.curState == GameState.Mothership)
            {
                GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);
                MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 2f);
                MessageDispatcher.SendMessage(EventsMessages.ACTIVATE_SHIELD);
            }
            
        }

        private void PlaneMoveToLandingPoint()
        {

            //plane.ChangeExhaust(0.3f, 2f);

            playerTransform.DOMove(aircraftTransform.position, 2f / _timeScale).SetEase(Ease.InOutSine).OnComplete(() =>

            {
                Invoke(nameof(MoveIn), 0.5f);
                //plane.ShowExhaust(false);
                plane.ShowHealthbar(false);
                if(boneFollower != null)
                {
                    boneFollower.enabled = true;
                }
                MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_SPEED_BG, GameConst.MAX_SPEED_BG, 0f);
                // plane.SetShoot(false);
            });
        }    

        private void ReduceOrderInlayer()
        {
            ren.sortingOrder = -1;
        }    

        private IEnumerator IESpawnWeldingVfx()
        {
            while(true)
            {
                SpawnWeldingVfx();
                yield return new WaitForSeconds(0.15f);
            }
        }    
        private void StopCoroutine()
        {
            if(coroutineSpawnWelding != null)
            {
                StopCoroutine(coroutineSpawnWelding);
                coroutineSpawnWelding = null;
            }    
        }    
        private void SpawnWeldingVfx()
        {
            float x = UnityEngine.Random.Range(-0.3f, 0.3f);
            float y = UnityEngine.Random.Range(0f, 0.3f);
            Vector3 pos = playerTransform.position + new Vector3(x,y,0);
            VfxManager.instance.SpawnWeldingVfx(pos);
        }

        private ICardData _selectCardItem;
        public void OnMMEvent(SelectCardEventData eventType)
        {
            _selectCardItem = eventType.selectCard;
        }
    }
	
}