using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
#if UNITY_EDITOR
using UnityExtensions.Editor;
#endif

namespace SpaceShip.SO_Data
{
    [CreateAssetMenu(fileName = "TalentsSO", menuName = "ScriptableObjects/TalentsSO")]
    public class TalentsSO : ScriptableObject
	{
		public List<Talent> allTalents;
		public ListTalentItemVariable normalTalents;
		public ListTalentItemVariable specialTalents;

#if UNITY_EDITOR
		[Button]
		public void LoadData()
		{
			allTalents.Clear();
			
			var entities = Bgdb_TalentTree.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
			foreach(Bgdb_TalentTree entity in entities)
			{
				Talent talent = new Talent();
				talent.id = entity.Bgdb_TalentID;
				talent.isSpecial = entity.Bgdb_IsSpecialtalent;
				talent.amount = entity.Bgdb_IncreaseAmount;
				talent.costGold = entity.Bgdb_CostGold;
				talent.isPercent = entity.Bgdb_IsPercent;
				if(talent.isSpecial)
				{
					talent.costPoint = entity.Bgdb_CostEvolutionPoint;

					foreach(var talentItem in specialTalents.Value.talentItems)
					{
						if(entity.Bgdb_TalentType == talentItem.ID)
						{
							talent.talentItem = talentItem;
							continue;
						}	
					}	
				}	
				else
				{
					talent.costPoint = entity.Bgdb_CostSkillPoint;

                    foreach (var talentItem in normalTalents.Value.talentItems)
                    {
                        if (entity.Bgdb_TalentType == talentItem.ID)
                        {
							talent.talentItem = talentItem;
                            continue;
                        }
                    }
                }	
				allTalents.Add(talent);
			}
            EditorUtility.SetDirty(this);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
        }
#endif
	}


	[System.Serializable]
	public class Talent
	{
		public int id;
		public bool isSpecial;
		public int amount;
		public int costGold;
		public int costPoint;
		public bool isPercent;
        public TalentItem talentItem;
	}
    [System.Serializable]
	public class ListTalentItem
	{
		public List<TalentItem> talentItems;
	}


}