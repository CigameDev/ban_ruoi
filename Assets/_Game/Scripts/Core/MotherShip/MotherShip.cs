using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class MotherShip : MonoBehaviour
	{
        [SerializeField] private Transform landingPoint;
        public Transform LandingPoint => landingPoint;
        private void Start()
        {
            MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
        }

        private void OnWaveMotherShip(IMessage rMessage)
        {
            MoveIn();
        }

        private void OnDestroy()
        {
            MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_MOTHRERSHIP, OnWaveMotherShip);
        }

        private void MoveIn()
        {
            transform.DOMove(Vector2.zero, 1f).SetEase(Ease.InSine).OnComplete(() =>
            {
                //gửi sự kiện player bay vào vị trí landingPoint
                //MoveOut();//test thoi ,sai logic
                Invoke(nameof(MoveOut), 3f);
            });
        }    

        private void MoveOut()
        {
            transform.DOMove(new Vector2(0, 10f), 1f).SetEase(Ease.InSine).OnComplete(() =>
            {
                transform.position = new Vector2(0f, -10f);
                //gửi sự kiện bắt đầu wave mới
                MessageDispatcher.SendMessage(this, EventsMessages.PLAY_WAVE_START, true, 2f);
                GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.WaveStart);

            });
        }    
    }
	
}