using System;

[Serializable]
public struct EnemyInfo
{
	public int idEnemy;

	public int count;

	public bool isQueue;

	public float timeDelay;

	public float speedMove;

	public int typePath;

	public int path;

	public EnemyInfo(int id, int c, bool isQ, float time, float speed, int type, int p)
	{
		idEnemy = id;
		count = c;
		isQueue = isQ;
		timeDelay = time;
		speedMove = speed;
		typePath = type;
		path = p;
	}
}
