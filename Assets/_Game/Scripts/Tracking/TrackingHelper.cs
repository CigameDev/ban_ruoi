using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Tracking
{
	
	public class TrackingHelper : MonoBehaviour
	{
		[ValueDropdown("GetDropdownValues")]
		public string eventName;
		private IEnumerable<string> GetDropdownValues()
		{
			
			foreach (FieldInfo field in typeof(Game02Tracking.EVENT_NAME).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
		public List<TrackingParam> trackingParams;

		private Dictionary<string, string> dictParams;

		private void Awake()
		{
			dictParams = new Dictionary<string, string>();
			foreach (var p in trackingParams)
			{
				dictParams.Add(p.paramName,p.paramValue);
			}
		}

		[Button]
		public void SendTracking()
		{
			if(Game02Tracking.Instance==null) return;
			Game02Tracking.Instance.LogEvent(eventName,dictParams);
		}
	}


	[System.Serializable]
	public class TrackingParam
	{
		[ValueDropdown("GetDropdownValues")]
		public string paramName = Game02Tracking.EVENT_PARAM.NAME;
		private IEnumerable<string> GetDropdownValues()
		{
			
			foreach (FieldInfo field in typeof(Game02Tracking.EVENT_PARAM).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
		[ValueDropdown("GetDropdownParamValue")]
		public string paramValue;
		
		private IEnumerable<string> GetDropdownParamValue()
		{
			
			foreach (FieldInfo field in typeof(Game02Tracking.EVENT_PARAM_VALUE).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
			{
				if (field.IsLiteral && !field.IsInitOnly)
				{
					yield return field.GetRawConstantValue().ToString();
				}
			}

		}
	}
}