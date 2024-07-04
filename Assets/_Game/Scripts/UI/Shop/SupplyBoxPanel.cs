using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
	
	public class SupplyBoxPanel : MonoBehaviour
	{
		[SerializeField] private SkeletonGraphic ske;
        [SerializeField] Button claimButton;
        [SerializeField] GameObject equipmentItem;
        private Spine.AnimationState skeState;

        public SkeletonDataAsset normalBox;
        public SkeletonDataAsset epicBox;

        [SpineAnimation] public string idle;
        [SpineAnimation] public string attack;
        private void Awake()
        {
            ske = GetComponentInChildren<SkeletonGraphic>();
            skeState = ske.AnimationState;
        }

        private void OnEnable()
        {
            //ske.skeletonDataAsset = epicBox;
            //ske.Initialize(true);
            //skeState = ske.AnimationState;
            //PlayAnim();
        }

        private void Start()
        {
            claimButton.onClick.AddListener(OnClickClaimButton);
        }

        public void PlayAnim()
        {
            skeState.ClearTrack(0);
            var trackEntry = skeState.SetAnimation(0, idle, false);
            skeState.AddAnimation(0, attack, false,0f);

            Invoke(nameof(ShowEquipment), 3f);
            Invoke(nameof(ShowClaimButton), 3.5f);
        }

        public void ShowEquipment()
        {
            Debug.Log("Show Equipment");
            equipmentItem.SetActive(true);
        }    
        private void OnClickClaimButton()
        {
            this.gameObject.SetActive(false);
        }    
        private void OnDisable()
        {
            claimButton.gameObject.SetActive(false);
            equipmentItem.SetActive(false);
            skeState.ClearTrack(0);
        }
        private void ShowClaimButton()
        {
            claimButton.gameObject.SetActive(true);
        }    
        private void OnDestroy()
        {
            claimButton.onClick.RemoveListener(OnClickClaimButton);
        }
        public void ShowSupplyBox(bool isEpic)
        {
            this.gameObject.SetActive(true);
            if(isEpic)
            {
                ske.skeletonDataAsset = epicBox;
            }    
            else
            {
                ske.skeletonDataAsset = normalBox;
            }

            ske.Initialize(true);
            skeState = ske.AnimationState;
            PlayAnim();

        }
    }
	
}