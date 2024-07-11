using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

    public class ChestReward : MonoBehaviour
    {
        [SerializeField] SkeletonGraphic ske;
        [SerializeField] GameObject _light;
        [SerializeField] GameObject received;
        [SerializeField] GameObject infoReward;

        List<string> animNames = new List<string>();

        private void Awake()
        {
            if (ske != null && ske.SkeletonData != null)
            {
                var skeData = ske.SkeletonData;
                foreach (var animation in skeData.Animations)
                {
                    animNames.Add(animation.Name);
                }
            }
        }
        public void ShowChestOpen()
        {
            _light.SetActive(false);
            received.SetActive(true);
            if (animNames.Count > 0 && animNames.Contains(GameConst.CHEST_OPEN))
            {
                ske.AnimationState.SetAnimation(0, GameConst.CHEST_OPEN, true);
            }
        }

        public void ShowChestUnlocked()
        {
            _light.SetActive(true);
            received.SetActive(false);
            if (animNames.Count > 0 && animNames.Contains(GameConst.CHEST_UNLOCKED))
            {
                ske.AnimationState.SetAnimation(0, GameConst.CHEST_UNLOCKED, true);
            }
        }

        public void ShowChestLocked()
        {
            _light.SetActive(false);
            received.SetActive(false);
            if (animNames.Count > 0 && animNames.Contains(GameConst.CHEST_LOCK))
            {
                ske.AnimationState.SetAnimation(0, GameConst.CHEST_LOCK, true);
            }

        }
    }

}