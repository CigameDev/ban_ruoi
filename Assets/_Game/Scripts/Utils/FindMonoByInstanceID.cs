using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class FindMonoByInstanceID : MonoBehaviour
	{
		public MonoBehaviour foundMono;
		[Button]
		public void FindMono(string monoID,MonoBehaviour exampleMono)
		{
			foundMono = null;
			foreach (var check in FindObjectsOfType(exampleMono.GetType()))
			{
				if (check.GetInstanceID() == monoID.convertToInt())
				{
					foundMono = (MonoBehaviour)check;
					return;
				}
			}
			Debug.Log("Not Found");
		}
	}
	
}