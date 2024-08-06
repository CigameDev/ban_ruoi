using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class AbilityAttackPatternController : MonoBehaviour
	{
		int _currentLevel = 1;
		public void Refresh()
		{
			UpdateLevel(_currentLevel);
		}

		public void SetLevel(int level)
		{
			_currentLevel = level;
			UpdateLevel(level);
		}
		public virtual void UpdateLevel(int level)
		{
			
		}
	}
	
}