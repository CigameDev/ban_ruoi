using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Google.Play.Review;


namespace SpaceShip.SDK
{
	
	public class RateManager : MonoBehaviour
	{
        public static RateManager instance;
        private ReviewManager _reviewManager;
        private PlayReviewInfo _playReviewInfo;
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        private void Start()
        {
            _reviewManager = new ReviewManager();
        }

        private IEnumerator RequestReviewFlow()
        {
            var requestFlowOperation = _reviewManager.RequestReviewFlow();
            yield return requestFlowOperation;
            if (requestFlowOperation.Error != ReviewErrorCode.NoError)
            {
                // Log error. For example, using requestFlowOperation.Error.ToString().
                yield break;
            }
            _playReviewInfo = requestFlowOperation.GetResult();

            var launchFlowOperation = _reviewManager.LaunchReviewFlow(_playReviewInfo);
            yield return launchFlowOperation;
            _playReviewInfo = null; // Reset the object
            if (launchFlowOperation.Error != ReviewErrorCode.NoError)
            {
                // Log error. For example, using requestFlowOperation.Error.ToString().
                yield break;
            }
        }

        public void RequestReview()
        {
            StartCoroutine(RequestReviewFlow());
        }

    }

}