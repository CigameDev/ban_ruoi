using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	/*[System.Serializable]
	public class SwitchBulletBeforeShot  : BaseAbilitySubController<SwitchBulletDependShotRate>
	{
        [InfoBox("This Only Apply for AbilityBaseUbhShot",InfoMessageType.Warning)]
		public GameObject prefabBullet;
        [MinValue(0)] public int shotNumber = 0;
        private int _countShot;
        private List<UbhBaseShot>  _shotLst;
        private List<GameObject> _originBullets;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        public IAbilityFindShooter findShooter;
        private List<UnityAction<int>> _actions;

        protected override void OnActive()
        {
            _shotLst = new List<UbhBaseShot>();
            _actions = new List<UnityAction<int>>();
            foreach (var s in findShooter.GetListShooter(_abilityShooterRuntime))
            {
                if (s is AbilityBaseUbhShot abilityBaseUbhShot)
                {
                    UnityAction<int> action = null;
                    _shotLst.Add(abilityBaseUbhShot);
                    var indexShot = _shotLst.Count - 1;
                    action = (int indexBullet) =>
                    {
                        OnBeforeShot(indexShot, indexBullet);
                    };
                    _actions.Add(action);
                    abilityBaseUbhShot.OnBeforeShotBullet += action;
                }
            }
        }

        private void OnBeforeShot(int indexShot, int indexBullet)
        {
            if (shotNumber == 0)
            {
                _shotLst[indexShot]._BulletPrefab = prefabBullet;
                return;
            }

            if (indexBullet == (shotNumber - 1))
            {
                _shotLst[indexShot]._BulletPrefab = prefabBullet;
            }else if(in)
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
	}*/
	
}