using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace SpaceShip.Utils
{
    public class TimelineSpeed : MonoBehaviour
    {
        public float newSpeed;
        public PlayableDirector pd;
        public bool useUpdate = true;

        void Start()
        {
            pd = GetComponent<PlayableDirector>();
            pd.playableGraph.GetRootPlayable(0).SetSpeed(newSpeed);
        }

        private void Update()
        {
            if (useUpdate && pd != null)
            {
                if (pd.playableGraph.IsValid())
                {
                    pd.playableGraph.GetRootPlayable(0).SetSpeed(newSpeed);
                }
                else
                {
                    Debug.Log("Not Valid Playable Graph");
                }
            }
        }
    }
}