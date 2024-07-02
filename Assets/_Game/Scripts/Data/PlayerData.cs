using System;
using SpaceShip.Core;

namespace SpaceShip.Data
{
    [Serializable]
    public class PlayerData
    {
        public DataSaveMap dataMap;
        public DataTalentTree dataTalent;
        public DataCurrency dataCurrency;

        public SaveLevelData saveLevelData;
        public Inventory Inventory => inventory;

        internal bool IsHasLastSaved()
        {
            return !(saveLevelData == null || saveLevelData.mapId <= 0 || saveLevelData.isRevivePopup);
        }


        public Inventory inventory = new Inventory();

    }
}