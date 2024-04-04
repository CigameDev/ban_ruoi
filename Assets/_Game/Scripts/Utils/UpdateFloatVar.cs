using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
	
	public class UpdateFloatVar : MonoBehaviour
	{
		public UnityEvent OnValueChanged;
		public FloatVariable floatVariable;
		public bool raiseEventOnEnable = true;

		private bool isSelfChanged;
		public float Value
		{
			set
			{
				isSelfChanged = true;
				floatVariable.Value = value;
			}
			get => floatVariable.Value;
		}

		private void OnEnable()
		{
			floatVariable.AddListener(OnChangedListened);
			if (raiseEventOnEnable)
			{
				OnChangedListened();
			}
		}

		private void OnDisable()
		{
			floatVariable.RemoveListener(OnChangedListened);
		}

		private void OnChangedListened()
		{
			if (isSelfChanged)
			{
				isSelfChanged = false;
				return;
			}
			OnValueChanged?.Invoke();
		}
	}
	
}