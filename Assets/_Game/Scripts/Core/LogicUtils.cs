using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class LogicUtils
	{
		public static Vector2 FindRandomPosInsideCircleClampScreenSize(
			Vector2 centerPos,
			float radius,
			Vector2 offsetScreen 
			)
		{
			var camSize = Camera.main.orthographicSize;
			var dimHeightHalf = camSize;
			var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            
			//clamp x by screen size
			var minX = Mathf.Max(-dimWidthHalf + offsetScreen.x, centerPos.x - radius);
			var maxX = Mathf.Min(dimWidthHalf - offsetScreen.x, centerPos.x + radius);
			var posX = minX + Random.Range(0f, 1f) * (maxX - minX);
			var r2 = Mathf.Pow(radius, 2);
			//distance pos x to player center
			var pureX = Mathf.Abs(centerPos.x - posX);
			//calculate range y by radius
			var maxY = Mathf.Sqrt(r2 - Mathf.Pow(pureX, 2));
			var minY = -maxY;
            
			//clamp y by screen height
			minY = Mathf.Max(-dimHeightHalf + offsetScreen.y, centerPos.y + minY);
			maxY = Mathf.Min(dimHeightHalf - offsetScreen.y, centerPos.y + maxY);
            
			//random y 
			var posY = minY + Random.Range(0f, 1f) * (maxY - minY);
			// Debug.Log($"FindAimPos2 {r2}/{pureX}/{minY}/{maxY}/{posX}/{posY}");
			return new Vector2(posX, posY);
		}

		public static CharacterStatComponentAgent AddBuffStat(GameObject gameObject,ValueModified valueModified,StatType statType,object source)
		{
			var iDamager = gameObject.GetComponent<IDamager>();
			if (iDamager != null)
			{
				var statHolder = gameObject.GetOrAddComponent<CharacterStatComponentAgent>();
				statHolder.AddStatModified(valueModified.GetValue(statType, source));
				return statHolder;
			}

			return null;
		}
	}
	
}