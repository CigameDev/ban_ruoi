using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public class ChangeCanvasLayerRuntime : MonoBehaviour
	{
		public string newLayer;
	    // Start is called before the first frame update
	    void Start()
	    {
		    // Obtain a reference to the canvas
		    Canvas canvas = gameObject.GetComponent<Canvas>();

			// Change the render layer
			if (!string.IsNullOrWhiteSpace(newLayer))
			{
				canvas.sortingLayerName = newLayer;
			}
	    }
	
	}
	
}