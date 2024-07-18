using SpaceShip.Core;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{

    public class ChestReward : MonoBehaviour
    {
        [SerializeField] SkeletonGraphic ske;
        [SerializeField] GameObject _light;
        [SerializeField] GameObject received;
        [SerializeField] InfoReward infoReward;
        [SerializeField] Button btnShowReward;
        [SerializeField] TextMeshProUGUI rewardMilestoneText;
        [SerializeField] int id;
        [HideInInspector] public ChapterRewardPanel chapterRewardPanel;
        List<string> animNames = new List<string>();

        public InfoReward InfoReward => infoReward;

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

        private void Start()
        {
            btnShowReward.onClick.AddListener(ClickShowReward);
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
        private void ClickShowReward()
        {
            if (infoReward.gameObject.activeSelf)
            {
                infoReward.gameObject.SetActive(false);
            }
            else
            {
                SetReward();
                infoReward.gameObject.SetActive(true);
            }
        }    

        private void SetReward()
        {
            List<IReward> listReward = chapterRewardPanel.GetListReward(id);
            infoReward.SetReward(listReward);
        }

        public void VisualMilestoneText(int map,int wave)
        {
            rewardMilestoneText.text = $"{map}-{wave}";
        }    
        private void OnDestroy()
        {
            btnShowReward.onClick.AddListener(ClickShowReward);

        }
    }

}