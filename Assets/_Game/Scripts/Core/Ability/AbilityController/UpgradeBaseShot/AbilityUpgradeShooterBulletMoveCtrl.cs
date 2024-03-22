using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class AbilityUpgradeShooterBulletMoveCtrl  : AbilityUpgradeController<AbilityUpgradeShooterBulletMoveCtrl>,IUpgradeSubShooter
	{
		[SerializeReference]
		public IBulletMoveCtrl bulletMoveCtrl;
        private List<AbilityBaseUbhShot> _baseShots = new();
        private List<IBulletMoveCtrl> _originMoveCtrls = new();

		protected override void DoUpgrade()
        {
            UpgradeShooters(_abilityRuntimeCtrl._shotControllers.SelectMany(x => x._ShotList).Where(x => x.isEnable).Select(x => x._ShotObj));
        }

        private void UpgradeShooters(IEnumerable<UbhBaseShot> baseShots)
        {
            _baseShots = new List<AbilityBaseUbhShot>();
            _originMoveCtrls = new List<IBulletMoveCtrl>();
            foreach (var shot in baseShots)
            {
                if (shot is AbilityBaseUbhShot cbnShot)
                {
                    _baseShots.Add(cbnShot);
                    _originMoveCtrls.Add(cbnShot.bulletMoveCtrl);
                    cbnShot.ChangeBulletMoveCtrl(bulletMoveCtrl.Clone());
                }
            }
        }

        protected override void DoDownGrade()
        {
            for (int i = 0; i < _baseShots.Count; i++)
            {
                _baseShots[i].ChangeBulletMoveCtrl(_originMoveCtrls[i]);
            }
        }


        public void DoUpgrade(Transform root)
        {
            UpgradeShooters(root.GetComponentsInChildren<AbilityBaseUbhShot>());
        }

        public void DoDowngrade(Transform root)
        {
            DoDownGrade();
        }

        IUpgradeSubShooter IUpgradeSubShooter.Clone()
        {
            return (IUpgradeSubShooter)Clone();
        }

        public override IAbilityUpgradeController Clone()
        {
            var clone = (AbilityUpgradeShooterBulletMoveCtrl)base.Clone();
            clone.bulletMoveCtrl = this.bulletMoveCtrl;
            return clone;
        }
	}
	
}