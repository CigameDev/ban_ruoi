using System.Collections.Generic;
using UnityEngine;

public class DataEnemy_Left : DataEnemy
{
	private void Awake()
	{
		if (PlayerPrefs.GetInt("mode") == 0)
		{
			Data data = Resources.Load<Data>("data");
			for (int i = 50; i < 100; i++)
			{
				List<int> idEnemy = base.idEnemy;
				EnemyInfo enemyInfo = data.list[i];
				idEnemy.Add(enemyInfo.idEnemy);
				List<int> count = base.count;
				EnemyInfo enemyInfo2 = data.list[i];
				count.Add(enemyInfo2.count);
				List<bool> isQueue = base.isQueue;
				EnemyInfo enemyInfo3 = data.list[i];
				isQueue.Add(enemyInfo3.isQueue);
				List<float> timeDelay = base.timeDelay;
				EnemyInfo enemyInfo4 = data.list[i];
				timeDelay.Add(enemyInfo4.timeDelay);
				List<float> speedMove = base.speedMove;
				EnemyInfo enemyInfo5 = data.list[i];
				speedMove.Add(enemyInfo5.speedMove);
				List<int> typePath = base.typePath;
				EnemyInfo enemyInfo6 = data.list[i];
				typePath.Add(enemyInfo6.typePath);
				List<int> path = base.path;
				EnemyInfo enemyInfo7 = data.list[i];
				path.Add(enemyInfo7.path);
			}
			for (int j = 150; j < 200; j++)
			{
				List<int> idEnemy2 = base.idEnemy;
				EnemyInfo enemyInfo8 = data.list[j];
				idEnemy2.Add(enemyInfo8.idEnemy);
				List<int> count2 = base.count;
				EnemyInfo enemyInfo9 = data.list[j];
				count2.Add(enemyInfo9.count);
				List<bool> isQueue2 = base.isQueue;
				EnemyInfo enemyInfo10 = data.list[j];
				isQueue2.Add(enemyInfo10.isQueue);
				List<float> timeDelay2 = base.timeDelay;
				EnemyInfo enemyInfo11 = data.list[j];
				timeDelay2.Add(enemyInfo11.timeDelay);
				List<float> speedMove2 = base.speedMove;
				EnemyInfo enemyInfo12 = data.list[j];
				speedMove2.Add(enemyInfo12.speedMove);
				List<int> typePath2 = base.typePath;
				EnemyInfo enemyInfo13 = data.list[j];
				typePath2.Add(enemyInfo13.typePath);
				List<int> path2 = base.path;
				EnemyInfo enemyInfo14 = data.list[j];
				path2.Add(enemyInfo14.path);
			}
		}
	}
}
