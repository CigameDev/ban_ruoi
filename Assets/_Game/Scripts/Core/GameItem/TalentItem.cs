using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    [CreateAssetMenu(menuName = "Game Item SO/Talent Item", fileName = "TalentItem.asset")]
    public class TalentItem : BaseItem
    {
        public bool isSpecial = false;
        public List<UpgradeCostConfig> upgradeCostConfigs;
        public StatModifier statModifier;
    }



    [System.Serializable]
    public class UpgradeCostConfig
    {
        public BaseAbstractItem itemCost;
        public DoubleValueLevel amountByLevel;
    }

    [System.Serializable]
    public class TalentBuffStatsEffectController : BaseUseItemController<TalentBuffStatsEffectController>
    {
        public StatModifier statModifier;
        public DoubleValueLevel levelStats;
        private CharacterStatComponent statsContainer;

        public override void Init(IOwnerEffect owner, BaseItem mainItem, SlotInventory slot)
        {
            base.Init(owner, mainItem, slot);
            owner.AddUseItemController(this);
        }

        public override bool IsSame(IBaseUseItemController controller)
        {
            return controller != null && controller is TalentBuffStatsEffectController;
        }

        public override void OnStart()
        {
            base.OnStart();
            if (Owner is PlaneController planeController)
            {
                statsContainer = planeController.GetComponent<CharacterStatComponent>();
                statModifier.Value = (float)levelStats.GetValueLevel(SlotInventory.dataExtend?.Level ?? 1);
                statsContainer.AddBuff(statModifier);
            }
        }

        public override void OnDestroy()
        {
            statsContainer.RemoveBuff(statModifier);
            base.OnDestroy();
        }

        public override IBaseUseItemController Clone()
        {
            var clone = (TalentBuffStatsEffectController)base.Clone();
            clone.statModifier = statModifier.Clone();
            clone.levelStats = levelStats;
            return clone;
        }
    }
}