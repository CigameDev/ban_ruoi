using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Equipment
{


	[CreateAssetMenu(menuName = "Game Item SO/ModifyRankExtractSO", fileName = "ModifyRankExtractSO.asset")]
	public class ModifyRankExtractSO : ControlExtractSO
	{
		public string saveKey;
		public int time = 1;
		public ItemRarity rarityAlter;
		public IntVariable intVariable;

		private int current = -1;

		public int Remain
		{
			get
			{
				return time - Current;
			}
		}

		public int Current
		{
			get
            {
                if (current == -1)
				{
					Debug.Log("ModifyRankExtractSO Current");
					current = GameDatabase.Instance.LoadData(saveKey, 0);
					if (current < 0) current = 0;
					UpdateRemainTimeInfo();
				}
				return current;
			}
			set { current = value; }
		}

		public void RefreshData()
		{
			UpdateRemainTimeInfo();
        }
        private void OnEnable()
        {
			Debug.Log("ModifyRankExtractSO OnEnable");
            current = -1;
        }


        public override ItemTreasureInfo Modify(ItemTreasureInfo result,
			CategoryExtractConfig characterEquipmentExtractConfig)
		{
			return null;
		}

		public override ItemTreasureInfo ExtractData(CategoryExtractConfig characterEquipmentExtractConfig,
			ItemTreasureInfo itemTreasureInfo)
		{
			Current++;
			if (Current == time)
			{
				itemTreasureInfo.rarityID = rarityAlter.ID;
			}

			if (itemTreasureInfo.rarityID == rarityAlter.ID)
			{
				Current = 0;
			}

			UpdateRemainTimeInfo();
			GameDatabase.Instance.SaveData(saveKey, Current);

			return itemTreasureInfo;
		}

		private void UpdateRemainTimeInfo()
		{
			if (intVariable != null)
			{
				intVariable.Value = time - Current;
			}
		}
	}
	
}