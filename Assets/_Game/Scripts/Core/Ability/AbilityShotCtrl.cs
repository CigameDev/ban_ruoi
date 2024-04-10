using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class AbilityShotCtrl : UbhShotCtrl
	{
		private int _indexShotQuery;
		

		public float TimeShot
		{
			get
			{
				return GetTimeShot();
			}
			set
			{
				SetTimeShot(value);
			}
		}
		public void SetIndexShotQuery(int index)
		{
			_indexShotQuery = index;
		}
		public float GetTimeShot()
		{
			if (_ShotList.Count <= _indexShotQuery) return 0;
			return _ShotList[_indexShotQuery]._AfterDelay;
		}

		public void SetTimeShot(float newTime)
		{
			if (_ShotList.Count <= _indexShotQuery) return;
			_ShotList[_indexShotQuery]._AfterDelay = newTime;
		}

		protected override void Awake()
		{
			base.Awake();
			statAffectAtEnd = true;//default ability
		}
	}
	
}