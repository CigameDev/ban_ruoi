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

    [System.Serializable]
    public class SimpleReward : BaseReward
    {
        public Sprite sprite;
        public int amount;
        public string name;
        public override bool ClaimReward()
        {
            Debug.Log("Nhan " + amount + " name");
            return true;
        }

        public override IReward Clone()
        {
            return new SimpleReward()
            {
                name = name,
                sprite = sprite,
                amount = amount,
            };
        }

        public override Sprite GetIcon()
        {
            return sprite;
        }

        public override string GetName()
        {
            return name;
        }

        public override string GetText()
        {
            return $"{amount}";
        }
    }
}