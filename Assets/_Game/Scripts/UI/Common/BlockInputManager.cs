using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.UI
{
	
	public class BlockInputManager : MonoBehaviour,MMEventListener<BlockInputData>
	{
        public GameEvent[] eventOpenBlock;
        public GameEvent[] eventCloseBlock;
        public UnityEvent OnOpen;
        public UnityEvent OnClose;

        private int _countCommand = 0;
        public float maxTimeOpen = 30f;
        private float _countdownClose;
        private bool isOpen;
        private Coroutine autoClose;

        private void OnEnable()
        {
            for (int i = 0; i < eventOpenBlock.Length; i++)
            {
                var evt = eventOpenBlock[i];
                evt?.AddListener(ShowBlock);
            }

            for (int i = 0; i < eventCloseBlock.Length; i++)
            {
                var evt = eventCloseBlock[i];
                evt?.AddListener(HideBlock);
            }
            
            MMEventManager.AddListener(this);
        }


        private void OnDisable()
        {
            MMEventManager.RemoveListener(this);
            for (int i = 0; i < eventOpenBlock.Length; i++)
            {
                var evt = eventOpenBlock[i];
                evt?.RemoveListener(ShowBlock);
            }

            for (int i = 0; i < eventCloseBlock.Length; i++)
            {
                var evt = eventCloseBlock[i];
                evt?.RemoveListener(HideBlock);
            }
        }

        private void ShowBlock()
        {
            _countCommand++;
            Debug.Log("Show Block");
            if (_countCommand > 0)
            {
                _countdownClose = maxTimeOpen;
                if (autoClose == null)
                {
                    autoClose = StartCoroutine(CorouAutoCloseInput());
                }

                if (!isOpen)
                {
                    OnOpen?.Invoke();
                    isOpen = true;
                }
            }
        }

        private void HideBlock()
        {
            _countCommand--;
            Debug.Log("Hide Block");
            if (_countCommand <= 0)
            {
                ForceClose();
            }
        }

        private void ForceClose()
        {
            _countCommand = 0;
            isOpen = false;
            StopAllCoroutines();
            autoClose = null;
            OnClose?.Invoke();
        }

        private IEnumerator CorouAutoCloseInput()
        {
            float timeStep = 1f;
            var wait = new WaitForSecondsRealtime(timeStep);
            while (_countdownClose > 0)
            {
                _countdownClose -= timeStep;
                if (_countdownClose <= 0)
                {
                    ForceClose();
                    _countdownClose = 0;
                    yield break;
                }

                yield return wait;
            }
        }

        public void OnMMEvent(BlockInputData eventType)
        {
            if (eventType.show)
            {
                ShowBlock();
            }
            else
            {
                HideBlock();
            }
        }
    }


    [Serializable]
    public struct BlockInputData
    {
        public bool show;
    }
}