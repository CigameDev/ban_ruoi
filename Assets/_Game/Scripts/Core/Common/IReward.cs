using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public interface IReward
    {
        public bool Claim();

        Sprite GetIcon();
        string GetText();
        string GetName();

        IReward Clone();
    }
    
    [System.Serializable]
    public abstract class BaseReward : IReward
    {
        public bool advancedOptions;

        public virtual bool Claim()
        {
            return ClaimReward();
        }

        public abstract bool ClaimReward();

        public abstract Sprite GetIcon();
        public abstract string GetText();
        public abstract IReward Clone();
        public abstract string GetName();
    }
}