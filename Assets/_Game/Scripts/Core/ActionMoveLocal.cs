using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ActionMoveLocal : Action
    {
        public float timeMove = 1;
        [Required]
        public Transform target;
        public Vector2 targetPos = Vector2.zero;
        public Ease easeX;
        public Ease easeY;
        private bool _isDone;

        public override void OnStart()
        {
            _isDone = false;
            base.OnStart();
            Move();
        }

        public override TaskStatus OnUpdate()
        {
            if (_isDone)
            {
                return TaskStatus.Success;
            }

            return TaskStatus.Running;
        }

        private void Move()
        {
            var sequence = DOTween.Sequence();
            sequence.AppendCallback(() =>
            {
                target.DOLocalMoveX(targetPos.x, timeMove).SetEase(easeX);
                target.DOLocalMoveY(targetPos.y, timeMove).SetEase(easeY);
            }).AppendInterval(timeMove).AppendCallback(() => { _isDone = true; });
        }
    }
}