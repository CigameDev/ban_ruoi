using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
	
	public class MonitorIntVariableValue : MonoBehaviour
	{

		public IntVariable intVariable;
		public int compareValue;
		public CompareOperation ope = CompareOperation.Equal;
		public UnityEvent OnMeetCondition;
		public UnityEvent OnNotMeetCondition;
		public bool onlyRaiseWhenChanged =true;
		private bool _isMeet;
		public bool enableCheckAndRaise;
		private void OnEnable()
		{
			intVariable.AddListener(OnValueChanged);
			_isMeet = IsValid(intVariable.Value);
			if (enableCheckAndRaise)
			{
				RaiseDependValue();
			}
		}

		private void RaiseDependValue()
		{
			if (_isMeet)
			{
				Debug.Log($"RaiseDependValue {compareValue} {ope} {intVariable.Value}");
				OnMeetCondition?.Invoke();	
			}
			else
			{
				OnNotMeetCondition?.Invoke();
			}
		}

		private void OnValueChanged(int arg0)
		{
			var checkMeet = IsValid(arg0);
			if (!onlyRaiseWhenChanged || _isMeet != checkMeet)
			{
				_isMeet = checkMeet;
				RaiseDependValue();
			}
		}

		private bool IsValid(int value)
		{
			switch (ope)
			{
				case CompareOperation.LessThan:
					return value < compareValue;
				case CompareOperation.LessThanOrEqual:
					return value <= compareValue;
				case CompareOperation.Equal:
					return value == compareValue;
				case CompareOperation.GreaterThanOrEqual:
					return value >= compareValue;
				case CompareOperation.GreaterThan:
					return value > compareValue;
				default:
					return false;
			}
		}

		private void OnDisable()
		{
			intVariable.RemoveListener(OnValueChanged);
		}
	}
	
}