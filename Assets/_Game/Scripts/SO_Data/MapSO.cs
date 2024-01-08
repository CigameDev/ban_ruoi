using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game02ToolEditor;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.SO_Data
{
		
	[CreateAssetMenu(menuName = "SO_Tools/MapSO",fileName = "MapSO")]
	public class MapSO : DataSO<Maps>
	{
		[Button]
		private void AddWave(int mapId,int idWave,int index=-1)
		{
			var d = data.maps.FirstOrDefault(x => x.id == mapId);
			if (d != null)
			{
				if (index > -1)
				{
					d.waveIds.Insert(index,idWave);
				}
				else
				{
					d.waveIds.Add(idWave);
				}
			}
			else
			{
				Debug.LogError($"Not Found Map Id {mapId}");
			}
		}
	}

	
}