using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
    public class SlotInventoryEvent : UnityEvent<SlotInventory> { }

    [CreateAssetMenu(
        fileName = "SlotInventoryVariable.asset",
        menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SlotInventory",
        order = 120)]
    public class SlotInventoryVariable : BaseVariable<SlotInventory, SlotInventoryEvent>
    {
    }
}