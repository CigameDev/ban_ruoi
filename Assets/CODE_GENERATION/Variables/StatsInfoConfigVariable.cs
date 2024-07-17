using System.Linq;
using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class StatsInfoConfigEvent : UnityEvent<StatsInfoConfig>
    {
    }

    [CreateAssetMenu(
        fileName = "StatsInfoConfigVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "StatsInfoConfig",
        order = 120)]
    public class StatsInfoConfigVariable : BaseVariable<StatsInfoConfig, StatsInfoConfigEvent>
    {
        public Sprite GetSpriteStat(StatModifier mod)
        {
            if (mod == null) return null;
            return Value.statExtraInfos.FirstOrDefault(x => x.statType == mod.statType)?.icon;
        }
        
        public string GetShortNameStat(StatModifier mod)
        {
            if (mod == null) return null;
            return Value.statExtraInfos.FirstOrDefault(x => x.statType == mod.statType)?.shortName;
        }

        public StatExtraInfo GetInfo(StatModifier mod)
        {
            if (mod == null) return null;
            return Value.statExtraInfos.FirstOrDefault(x => x.statType == mod.statType);
        }
    }
}