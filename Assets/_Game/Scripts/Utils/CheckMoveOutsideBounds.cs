using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
	
	public class CheckMoveOutsideBounds : MonoBehaviour
	{
		public UnityEvent onOutsideBounds;

		public Transform transformCheck;

		public Vector2 minMaxX = new Vector2(0f,1f);

		public Vector2 minMaxY= new Vector2(0f,1f);

		public bool debug;

		private bool _isFireEvent;
	    // Update is called once per frame
	    void Update()
	    {
		    if (!_isFireEvent && IsOutSideBounds())
		    {
			    onOutsideBounds?.Invoke();
			    _isFireEvent = true;
		    }
	    }

	    private void OnEnable()
	    {
		    _isFireEvent = false;
	    }

	    private bool IsOutSideBounds()
	    {
		    // Convert the object's position from world space to viewport space
		    Vector3 viewportPos = Camera.main.WorldToViewportPoint(transformCheck.position);
		    if (debug)
		    {
			    Debug.Log($"Current Pos {viewportPos}");
		    }
		    // Check if the object is outside the viewport bounds (0.0 to 1.0 in x and y directions)
		    if(viewportPos.x < minMaxX.x || viewportPos.x > minMaxX.y || viewportPos.y < minMaxY.x || viewportPos.y > minMaxY.y)
		    {
			    return true;    // The targetTransform is outside the bounds
		    }
		    else
		    {
			    return false;   // The targetTransform is within bounds
		    }
	    }
	}
	
}