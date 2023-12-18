using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Game02ToolEditor
{
    public static class EventDispatcher
    {
        public static Dictionary<string, UnityEvent<object>> events = new Dictionary<string, UnityEvent<object>>();

        //Create a class that actually inheritance from MonoBehaviour
        public class EventDispatcherObject : MonoBehaviour { }

        //Variable reference for the class
        private static EventDispatcherObject myStaticMB;



        //Now Initialize the variable (instance)
        private static void Init()
        {
            //If the instance not exit the first time we call the static class
            if (myStaticMB == null)
            {
                //Create an empty object called MyStatic
                GameObject gameObject = new GameObject("EventDispatcherObject");


                //Add this script to the object
                myStaticMB = gameObject.AddComponent<EventDispatcherObject>();
            }
        }

        public static void RegisterListener(string eventID, UnityEvent<object> callback = null)
        {
            if (!events.ContainsKey(eventID))
            {
                UnityEvent<object> action = callback;
                if (callback == null) action = new UnityEvent<object>();
                events.Add(eventID, action);
            }
        }

        // Post event, this will notify all listener which register to listen for eventID
        public static void TriggerEvent(string eventID, object param)
        {
            if (events.ContainsKey(eventID)) events[eventID].Invoke(param);
        }

        public static void AddListener(string eventID, UnityAction<object> callback)
        {
            Init();
            myStaticMB.StartCoroutine(AsignListener(eventID, callback));
        }

        private static IEnumerator AsignListener(string eventString, UnityAction<object> callback)
        {
            yield return new WaitUntil(() => { return events.ContainsKey(eventString); });
            events[eventString].AddListener(callback);
        }

        public static void RemoveListener(string eventID, UnityAction<object> callback)
        {
            if (events.ContainsKey(eventID)) events[eventID].RemoveListener(callback);
        }

        // Use for Unregister, not listen for an event anymore.
        public static void RemoveEvent(string eventID)
        {
            if (events.ContainsKey(eventID)) events.Remove(eventID);
        }

    }
}