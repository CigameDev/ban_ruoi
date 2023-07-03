using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DataEnemy : MonoBehaviour
{
	public List<int> idEnemy;

	public List<int> count;

	public List<bool> isQueue;

	public List<float> timeDelay;

	public List<float> speedMove;

	public List<int> typePath;

	public List<int> path;
}
