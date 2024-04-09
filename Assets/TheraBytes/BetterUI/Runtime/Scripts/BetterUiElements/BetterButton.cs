using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SpaceShip.Tracking;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TheraBytes.BetterUi
{   
    [HelpURL("https://documentation.therabytes.de/better-ui/BetterButton.html")]
    [AddComponentMenu("Better UI/Controls/Better Button", 30)]
    public class BetterButton : Button, IBetterTransitionUiElement
    {
        public List<Transitions> BetterTransitions { get { return betterTransitions; } }

        [SerializeField, DefaultTransitionStates]
        List<Transitions> betterTransitions = new List<Transitions>();

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);

            if (!(base.gameObject.activeInHierarchy))
                return;

            foreach (var info in betterTransitions)
            {
                info.SetState(state.ToString(), instant);
            }
        }

        private TrackingHelper _trackingHelper;
        protected override void Awake()
        {
            base.Awake();
            _trackingHelper = GetComponent<TrackingHelper>();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
            if (_trackingHelper != null)
            {
                _trackingHelper.SendTracking();
            }
        }
    }
}
