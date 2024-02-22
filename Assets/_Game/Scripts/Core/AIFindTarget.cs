using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public class AIFindTarget : MonoBehaviour
    {
        [FormerlySerializedAs("selectPosition")] [SerializeReference] public IFindTarget findTarget;

        public float speedTurn = 30f;
        public float timeRecheck = 1f;
        private Coroutine _corouFind;
        public float maxAngel = 70;
        public Vector2 randomMove;
        private void OnEnable()
        {
            _corouFind = StartCoroutine(FindTarget());
            StartCoroutine(RandomMove());
        }

        private IEnumerator RandomMove()
        {
            while (true)
            {
                transform.DOLocalMove(new Vector2(Random.Range(-randomMove.x, randomMove.x),Random.Range(-randomMove.y,randomMove.y)),
                    1f);
                yield return new WaitForSeconds(1f);
            }
        }

        private void OnDisable()    
        {
            StopAllCoroutines();
        }

        private void Update()
        {
            if (_supplyPosition != null)
            {
                float angel = Vector2.SignedAngle(Vector2.up,
                    _supplyPosition.GetPosition() - (Vector3)transform.position);
                if (Mathf.Abs(angel) <= maxAngel)
                {
                    transform.localRotation = Quaternion.RotateTowards(transform.localRotation,
                        Quaternion.Euler(0f, 0f, angel),
                        speedTurn * Time.deltaTime);
                }
                else
                {
                    transform.localRotation = Quaternion.RotateTowards(transform.localRotation,
                        Quaternion.identity, speedTurn * Time.deltaTime);
                }
            }
            else
            {
                transform.localRotation = Quaternion.RotateTowards(transform.localRotation,
                    Quaternion.identity, speedTurn * Time.deltaTime);
            }
        }

        private ISupplyPosition _supplyPosition;

        private IEnumerator FindTarget()
        {
            if (findTarget.GetTargetTransform(out var target,transform))
            {
                if (target.TryGetComponent<ISupplyPosition>(out var supplyPosition))
                {
                    _supplyPosition = supplyPosition;
                    supplyPosition.RegisterOnStopSupply(OnStopSupply);
                    yield break;
                }
            }

            yield return new WaitForSeconds(timeRecheck);
            StartCoroutine(FindTarget());
        }

        private void OnStopSupply()
        {
            if (_supplyPosition != null)
            {
                _supplyPosition.UnRegisterOnStopSupply(OnStopSupply);
            }

            _supplyPosition = null;
            StartCoroutine(FindTarget());
        }
    }
}