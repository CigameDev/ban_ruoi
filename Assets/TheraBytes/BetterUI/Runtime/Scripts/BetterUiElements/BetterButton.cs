using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AudioManager;
using Sirenix.OdinInspector;
using SpaceShip.Audio;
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
        public bool sfxBtn = true;
        
        [ShowIf("sfxBtn")] public string btnSound = AudioConstant.BUTTON_SFX;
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

        
        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
            if (sfxBtn && !SoundManager.Instance.IsDestroyed())
            {
                SoundManager.Instance.PlaySound(btnSound);
            }
        }
    }
}
