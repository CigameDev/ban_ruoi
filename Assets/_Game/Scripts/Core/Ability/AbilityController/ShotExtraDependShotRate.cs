using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MEC;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class ShotExtraDependShotRate : BaseAbilitySubController<ShotExtraDependShotRate>
    {
        [MinValue(2)] public int everyNShot = 1;
        private int _countShot;
        private UbhBaseShot _shot;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        private bool _waitEndShot;
        public float delayTime = 0.3f;
        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.alterFinishedShot += OnShotFinished;
        }

        private Action _callbackMemory;
        private void OnShotFinished(Action finishCallback)
        {
            _countShot++;
            
            
            if (_waitEndShot)
            {
                _waitEndShot = false;
                UndoChangeShotParams();
                _countShot = 0;
                _callbackMemory?.Invoke();
                _callbackMemory = null;
                return;
            }
            
            if (!_waitEndShot && _countShot == (everyNShot - 1))
            {
                _callbackMemory = finishCallback;
                ApplyChangeShotParams();
                _waitEndShot = true;
                Timing.CallDelayed(delayTime, Segment.Update, () =>
                {
                    _shot.ForceShot(true);
                });
            }
            else
            {
                finishCallback?.Invoke();
            }

            
        }

        private void ApplyChangeShotParams()
        {
            foreach (var mod in modifiedShotParams)
            {
                mod.DoModified(_shot);
            }
        }

        private void UndoChangeShotParams()
        {
            for (int i = modifiedShotParams.Count - 1; i >= 0; i--)
            {
                modifiedShotParams[i].UnDoModified(_shot);
            }
        }
        protected override void OnDeActive()
        {
            if (_shot != null)
            {
                _shot.alterFinishedShot -= OnShotFinished;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (ShotExtraDependShotRate)base.Clone();
            clone.everyNShot = this.everyNShot;
            clone.delayTime = this.delayTime;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
	
}