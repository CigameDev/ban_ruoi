using System.Collections;
using System.Collections.Generic;
using Game02ToolEditor;
using UnityEngine;

namespace SpaceShip.SO_Data
{
	[CreateAssetMenu(fileName = "CallMinionConfig", menuName = "Game02/CallMinionConfig", order = 1)]
	public class CallMinionConfig : ScriptableObject
	{
		// public PathInWave path;
		// public FormationInWave formation;
		// public float delayWave = 0.3f;
		public int totalColumn = 7;
		public int totalWave => waveFormation.Count;
		public List<string> waveFormation;
		public bool isRandomWave = true;
		public string GetWavePath(int index)
		{
			if (isRandomWave)
			{
				return waveFormation[Random.Range(0, waveFormation.Count)];
			}
			return waveFormation[index];
		}
		// public int totalColumn = 7;
		// 
		// public GameObject prefabEnemy;
		public float minDelay = 0.1f;
		public float maxDelay = 0.3f;
		public float GetDelayBetween()
		{
			return Random.Range(minDelay, maxDelay);
		}
	}
	
}