using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Equipment
{
    public abstract class ControlExtractSO : ScriptableObject
    {
        public abstract ItemTreasureInfo Modify(ItemTreasureInfo result,
            CategoryExtractConfig characterEquipmentExtractConfig);

        public abstract ItemTreasureInfo ExtractData(CategoryExtractConfig characterEquipmentExtractConfig,
            ItemTreasureInfo itemTreasureInfo);
    }
}