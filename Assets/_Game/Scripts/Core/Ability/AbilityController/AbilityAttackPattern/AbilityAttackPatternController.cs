using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class AbilityAttackPatternController : MonoBehaviour
	{
		int _currentLevel = 0;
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

		public int IncreaseLevel(int level)
		{
			_currentLevel += level;
			UpdateLevel(_currentLevel);
			return _currentLevel;
		}
		
		public int DecreaseLevel(int level)
		{
			_currentLevel -= level;
			UpdateLevel(_currentLevel);
			return _currentLevel;
		}

		public virtual void SetActive(bool active)
		{
		}
	}
	
}