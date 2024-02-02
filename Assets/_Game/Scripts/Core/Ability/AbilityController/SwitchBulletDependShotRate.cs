using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class SwitchBulletDependShotRate : BaseAbilitySubController<SwitchBulletDependShotRate>
    {
        public GameObject prefabBullet;
        [MinValue(2)] public int everyNShot = 3;
        private int _countShot;
        private UbhBaseShot _shot;
        private Func<GameObject> _originSupplyBullet;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;

        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.OnFinishedShot += OnShotFinished;
            _originSupplyBullet = _shot.SupplyBullet;
        }

        private void OnShotFinished()
        {
            _countShot++;
            if (_countShot == (everyNShot - 1))
            {
                _shot.SupplyBullet = GetBullet;
                ApplyChangeShotParams();
            }

            if (_countShot >= (everyNShot))
            {
                _shot.SupplyBullet = _originSupplyBullet;
                UndoChangeShotParams();
                _countShot = 0;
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

        private GameObject GetBullet()
        {
            return prefabBullet;
        }

        protected override void OnDeActive()
        {
            if (_shot != null)
            {
                _shot.OnFinishedShot -= OnShotFinished;
                _shot.SupplyBullet = _originSupplyBullet;
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (SwitchBulletDependShotRate)base.Clone();
            clone.prefabBullet = this.prefabBullet;
            clone.everyNShot = this.everyNShot;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
	
}