using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
	
	public class ListenMessageUtil : MonoBehaviour
	{
		public UnityEvent OnAction;
	    
	    public void Action()
	    {
		    OnAction?.Invoke();
	    }
	}
	
}