using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if HAS_GOOGLE_PLAY
using Google.Play.Review;
#endif


namespace SpaceShip.SDK
{
	
	public class RateManager : MonoBehaviour
	{
        public static RateManager instance;

#if HAS_GOOGLE_PLAY
        private ReviewManager _reviewManager;
        private PlayReviewInfo _playReviewInfo;
#endif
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
#if HAS_GOOGLE_PLAY

            _reviewManager = new ReviewManager();
#endif
        }

        private IEnumerator RequestReviewFlow()
        {
#if HAS_GOOGLE_PLAY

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
#else
            yield return null;
            Debug.LogError("Khong co google play review");
#endif
            //var requestFlowOperation = _reviewManager.RequestReviewFlow();
            //yield return requestFlowOperation;
            //if (requestFlowOperation.Error != ReviewErrorCode.NoError)
            //{
            //    // Log error. For example, using requestFlowOperation.Error.ToString().
            //    yield break;
            //}
            //_playReviewInfo = requestFlowOperation.GetResult();

            //var launchFlowOperation = _reviewManager.LaunchReviewFlow(_playReviewInfo);
            //yield return launchFlowOperation;
            //_playReviewInfo = null; // Reset the object
            //if (launchFlowOperation.Error != ReviewErrorCode.NoError)
            //{
            //    // Log error. For example, using requestFlowOperation.Error.ToString().
            //    yield break;
            //}


        }

        public void RequestReview()
        {
            StartCoroutine(RequestReviewFlow());
        }

    }

}