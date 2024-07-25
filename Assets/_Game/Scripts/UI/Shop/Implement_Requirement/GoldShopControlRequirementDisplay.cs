using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.UI
{
    public class GoldShopControlRequirementDisplay : IControlRequirementDisplay
    {
        public BaseItem item;
        public Sprite GetIcon(BaseRequirement requirement)
        {
            return item.GetIcon("Default");
        }

        public string GetTextCost(BaseRequirement requirement)
        {
            string result = string.Empty;
            if (requirement.availableControl != null && requirement.availableControl is NumberTimeAvaiable numberTimeAvaiable)
            {
                result = $"{numberTimeAvaiable.numberTime - numberTimeAvaiable.CurrentTime}/{numberTimeAvaiable.numberTime}";
            }
            return result;
        }
    }

}