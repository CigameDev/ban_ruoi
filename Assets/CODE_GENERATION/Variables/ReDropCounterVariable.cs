using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ReDropCounterEvent : UnityEvent<ReDropCounter> { }

	[CreateAssetMenu(
	    fileName = "ReDropCounterVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "DropItem/ReDropCounter",
	    order = 122)]
	public class ReDropCounterVariable : BaseVariable<ReDropCounter, ReDropCounterEvent>
	{
		public void SetAllowCount(bool allow)
        {
			Value.allowCount = allow;
        }

		public void UpdateCounter()
        {
			if(Value.allowCount)
				Value.count += 1;
        }

		public void ResetCounter()
        {
			Value.count = 0;
			Value.allowCount = false;
		}

		public int GetCounter()
        {
			return Value.count;
        }

		public bool GetAllowCounter()
		{
			return Value.allowCount;
		}
	}
}