using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.SO_Data
{
    [System.Serializable]
    public class GoldReward : BaseReward
    {
        public int amount;
        public override bool ClaimReward()
        {
            throw new System.NotImplementedException();
        }

        public override IReward Clone()
        {
            throw new System.NotImplementedException();
        }

        public override Sprite GetIcon()
        {
            throw new System.NotImplementedException();
        }

        public override string GetName()
        {
            return "Gold";
        }

        public override string GetText()
        {
            throw new System.NotImplementedException();
        }
    }

}