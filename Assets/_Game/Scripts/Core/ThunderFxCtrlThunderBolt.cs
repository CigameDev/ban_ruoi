using System.Collections;
using System.Collections.Generic;
using DigitalRuby.ThunderAndLightning;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ThunderFxCtrlThunderBolt : ThunderFxCtrl
    {
        protected override void Update()
        {
        }

        public override void Show(ISupplyPosition from, ISupplyPosition to)
        {
            base.Show(from, to);
            UpdateThunderPoints();
        }

        protected override void Clear()
        {
            if (_to != null)
            {
                _to.UnRegisterOnStopSupply(OnToTargetStop);
                _to = null;
            }

            if (_from != null)
            {
                _from.UnRegisterOnStopSupply(OnFromTargetStop);
                _from = null;
            }

            // LightningSplineScript.StopAllCoroutines();
            isShow = false;
            Recycle();
        }

        
    }
}