using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game02ToolEditor;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.SO_Data
{
	[CreateAssetMenu(menuName = "SO_Tools/WaveSO",fileName = "WaveSO")]
	public class WaveSO : DataSO<Waves>
	{
		public WaveData waveEdit;

		[Button]
		private void FindWave(int idWave)
		{
			waveEdit = data.waveDatas.FirstOrDefault(x => x.id == idWave);
		}
		
		[Button]
		private void ListAllWaveTrap()
		{
			var result = "";
			foreach (var d in data.waveDatas)
			{
				if (d.isTrap)
				{
					result += " " + d.id;
				}
			}
			
			Debug.Log($"List Wave Trap: {result}");
		}
	}
	
}