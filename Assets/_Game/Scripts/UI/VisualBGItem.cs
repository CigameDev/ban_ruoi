using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	
	public class VisualBGItem : MonoBehaviour
	{
		private RectTransform rect;
	    void Start()
	    {
	        rect = GetComponent<RectTransform>();
			rect.localScale = Vector2.zero;
	    }
	}
	
}