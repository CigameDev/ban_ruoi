using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class UpdateFloatVar : MonoBehaviour
	{
		public FloatVariable floatVariable;

		public float Value
		{
			set => floatVariable.Value = value;
			get => floatVariable.Value;
		}

	}
	
}