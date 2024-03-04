using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	public class BaseBouncingBehavior : MonoBehaviour
	{
		public Transform mainTransform;
		public UnityEvent OnReflect;
		public int maxTime = 1;
		protected Vector3 _originOffset;
		protected int _currentTime = 0;
		public Transform MainTransform
		{
			get
			{
				if (mainTransform == null)
				{
					mainTransform = gameObject.transform;
				}

				return mainTransform;
			}
		}
		private void Awake()
		{
			_originOffset = transform.position - MainTransform.position;
		}
		
        private void OnEnable()
        {
            _currentTime = 0;
        }
	}
	
}