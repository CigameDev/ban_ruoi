using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class AddSubShooterDependShotAfterTime : BaseAbilitySubController<AddSubShooterDependShotAfterTime>
    {
        public GameObject prefabShooter;
        public float delay = 1f;
        private UbhBaseShot _shot;
        private UbhBaseShot _subShot;
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        [SerializeReference] public List<IBulletBehavior> bulletBehaviors;

        protected override void OnActive()
        {
            _shot = _abilityShooterRuntime._shotControllers.First()._ShotList[0]._ShotObj;
            _shot.OnFinishedShot += OnShotFinished;
            _subShot = Object.Instantiate(prefabShooter, _shot.transform).GetComponent<UbhBaseShot>();
            _subShot.OnBulletReady += OnBulletReady;
            foreach (var m in modifiedShotParams)
            {
                m.DoModified(_subShot);
            }
        }

        private void OnBulletReady(UbhBullet bullet)
        {
            foreach (var b in bulletBehaviors)
            {
                bullet.AddBulletBehavior(b.Clone());
            }
        }

        private void OnShotFinished()
        {
            var sequence = DOTween.Sequence();
            sequence.AppendInterval(delay).AppendCallback(() => { _subShot.Shot(); });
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
            if (_subShot != null)
            {
                _shot.OnFinishedShot -= OnShotFinished;
                _subShot.OnBulletReady -= OnBulletReady;
                Object.Destroy(_subShot.gameObject);
            }
        }

        public override IAbilitySubController Clone()
        {
            var clone = (AddSubShooterDependShotAfterTime)base.Clone();
            clone.prefabShooter = this.prefabShooter;
            clone.delay = this.delay;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            clone.bulletBehaviors = bulletBehaviors.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
	
}