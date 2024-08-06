using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityExtensions.Tween;

namespace SpaceShip.UI
{
    [DefaultExecutionOrder(100)]
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance;
        public List<Tutorial> tutorials;
        private int indexTut;
        public PlayerDataVariable playerDataVar;
        public float handRefSize = 0;
        public RectTransform handPointClick;
        private RectTransform parentHandPoint;

        private List<Tutorial> _canPlayTuts;
        private Button _buttonHandPoint;
        [SerializeField] private GameObject blockInput;
        public static bool isHaveTut;
        public bool skipTut;
        public float delayPlayTut = 0.1f;
        private Tutorial _activeTut;
        public Tutorial ActiveTut => _activeTut;
        public IntVariable loadingSceneStatus;
        private List<Tutorial> tutPlayed;
        public DialogueCtrl dialogueCtrl;
        public FloatPopupCtrl floatPopupCtrl;
        public UIElement tapToContinueElement;
        public UnityAction OnTapContinue;
        public UIElement blackCurtain;

        private Button HandPointBtn
        {
            get
            {
                if (_buttonHandPoint == null)
                {
                    _buttonHandPoint = handPointClick.GetComponentInChildren<Button>();
                }

                return _buttonHandPoint;
            }
        }

        public static bool _isPlaying = false;
        public static bool _waitToTut = false;

        public static bool IsTutPlaying
        {
            get { return _isPlaying || _waitToTut; }
            private set
            {
                // Debug.Log($"Set Is Playing {value}'");
                _isPlaying = value;
            }
        }

        public void Awake()
        {
            Instance = this;
            /*if (!ES3.KeyExists(UIConstants.KEY_TUT_IN_GAME_DONE))
            {
                gameObject.SetActive(false);
                return;
            }*/

            tutPlayed = new List<Tutorial>();
            parentHandPoint = handPointClick.parent.GetComponent<RectTransform>();
            HideBlockInput();
            IsTutPlaying = false;
            tutorials.RemoveAll(x => x.IsTutDone());
            isHaveTut = tutorials.Count > 0;
            InitAllTut();
        }

        private void OnEnable()
        {
            _waitToTut = false;
            foreach (var t in tutorials)
            {
                t.OnActive();
            }
        }

        private void OnDisable()
        {
            StopCurrentTut();
            StopAllCoroutines();
            _corouStartPlayTut = null;
            foreach (var t in tutorials)
            {
                t.OnDeActive();
            }
        }

        private void StopCurrentTut()
        {
            if (IsTutPlaying)
            {
                _activeTut?.Stop();
                IsTutPlaying = false;
            }
        }


        private void Start()
        {
            CheckForTutsCanActive();
            // CheckForPlayTut();
            StartCorouCheckPlayTut();
        }

        private void InitAllTut()
        {
            foreach (var tut in tutorials)
            {
                tut.OnInit(this);
            }
        }

        private void CheckForTutsCanActive()
        {
            _canPlayTuts = new List<Tutorial>();
            foreach (var tut in tutorials)
            {
                if (tut.IsCanPlay() && !tutPlayed.Contains(tut)) //avoid some tut error 
                {
                    _canPlayTuts.Add(tut);
                }
            }

            // Debug.Log($"Tut number can active {_canPlayTuts.Count}");

            ReOrderReadyTutPriority();
        }

        private void ReOrderReadyTutPriority()
        {
            //ToDo: order _canPlayTus by priority
            _canPlayTuts = _canPlayTuts.OrderBy(x => x.order).ToList();
        }

        public void CheckForPlayTut()
        {
            // Debug.Log($"Tut CheckForPlayTut");
            if (IsTutPlaying) return;
            _activeTut = FindTutToPlay();
            // Debug.Log($"Tut CheckForPlayTut Find");
            if (_activeTut != null)
            {
                // Debug.Log($"Tut CheckForPlayTut Found {_activeTut.tutId}");
                IsTutPlaying = true;
                ShowBlockInput();
                HideBlockInput();
                _activeTut.Play();
                MMEventManager.TriggerEvent(new PlayTutEvent()
                {
                    tutId = _activeTut.tutId
                });
                // StartCoroutine(DoDelayActionRealTime(0.1f, () =>
                // {
                //     HideBlockInput();
                //     tutPlay.Play();
                // }));
            }
        }

        private Coroutine _corouStartPlayTut;

        private void StartCorouCheckPlayTut()
        {
            if (IsTutPlaying) return;
            if (_corouStartPlayTut != null)
            {
                StopCoroutine(_corouStartPlayTut);
                _corouStartPlayTut = null;
            }

            _corouStartPlayTut = StartCoroutine(WaitForPlayTut());
        }

        private IEnumerator WaitForPlayTut()
        {
            yield return new WaitForEndOfFrame();
            _waitToTut = true;
            while (!IsCanPlayTut())
            {
                yield return new WaitForEndOfFrame();
            }
            Debug.Log("Game playing check");
            _waitToTut = false;
            CheckForPlayTut();
        }

        private bool IsCanPlayTut()
        {
            return loadingSceneStatus.Value == 0 && !HomeView.IsPlaying;
        }

        private IEnumerator DoDelayActionRealTime(float delay, Action action)
        {
            yield return new WaitForSecondsRealtime(delay);
            action?.Invoke();
        }

        private Tutorial FindTutToPlay()
        {
            return _canPlayTuts.FirstOrDefault();
        }

        public void OnTutEnd()
        {
            tutPlayed.Add(_activeTut);
            MMEventManager.TriggerEvent(new PlayTutEvent()
            {
                tutId = _activeTut?.tutId ?? "TutEmtpy",
                isStart = false
            });
            _activeTut = null;
            IsTutPlaying = false;
            CheckForTutsCanActive();
            // CheckForPlayTut();
            StartCorouCheckPlayTut();
        }

        public void OnTutAvailableChanged(Tutorial tutorial)
        {
            CheckForTutsCanActive();
            // CheckForPlayTut();
            StartCorouCheckPlayTut();
        }

        #region tut util action

        public void ShowBlockInput()
        {
            blockInput?.SetActive(true);
        }

        public void HideBlockInput()
        {
            blockInput?.SetActive(false);
        }

        public IEnumerator DoDelayAction(float delay, UnityAction action)
        {
            yield return new WaitForSecondsRealtime(delay);
            action?.Invoke();
        }

        public void ShowHandAtPos(Vector3 worldPoint, UnityAction callbackPlayerPress)
        {
            ShowHandAtPos(worldPoint, callbackPlayerPress, Vector2.zero);
        }

        private RectTransform targetToPoint;

        private Coroutine ensureHandAtTarget;

        private void StopCorouHandTarget()
        {
            if (ensureHandAtTarget != null)
            {
                StopCoroutine(ensureHandAtTarget);
                ensureHandAtTarget = null;
            }

            targetToPoint = null;
        }

        private IEnumerator KeepHandAtTarget()
        {
            do
            {
                ShowHandAtPos(targetToPoint.TransformPoint(targetToPoint.rect.center), null, Vector2.zero);
                yield return new WaitForSeconds(0.05f);
            } while (targetToPoint != null);
        }

        public void ShowHandAtTarget(GameObject target, UnityAction callbackPlayerPress)
        {
            StopCorouHandTarget();
            targetToPoint = target.GetComponent<RectTransform>();
            var size = new Vector2(targetToPoint.rect.width, targetToPoint.rect.height);
            if (handRefSize > 0)
            {
                handPointClick.transform.localScale = Vector3.one * Mathf.Max(size.x, size.y) / handRefSize;
            }

            ShowHandAtPos(targetToPoint.TransformPoint(targetToPoint.rect.center), callbackPlayerPress, Vector2.zero);
            ensureHandAtTarget = StartCoroutine(KeepHandAtTarget());
        }

        public void ShowHandAtPos(Vector3 worldPoint, UnityAction callbackPlayerPress, Vector2 offset)
        {
            if (callbackPlayerPress != null)
            {
                HandPointBtn.onClick.RemoveAllListeners();
                HandPointBtn.onClick.AddListener(callbackPlayerPress);
            }

            // var parent = handPointClick.transform.parent;
            parentHandPoint.gameObject.SetActive(true);
            // Debug.DrawLine(worldPoint, worldPoint + Vector3.up * 10, Color.red, 10f);
            // Debug.DrawLine(worldPoint, worldPoint + Vector3.right * 10, Color.red, 10f);
            PositionUIPos(handPointClick, worldPoint,
                parentHandPoint);
        }

        public void HideHand()
        {
            StopCorouHandTarget();
            HandPointBtn.onClick.RemoveAllListeners();
            parentHandPoint.gameObject.SetActive(false);
        }

        protected void PositionUIPos(RectTransform target, Vector3 worldPoint, RectTransform transformRoot)
        {
            Vector2 anchoredPosition = WorldToCanvasPosition(worldPoint, transformRoot);
            target.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
        }

        protected Vector2 WorldToCanvasPosition(Vector3 worldPosition, RectTransform transformRoot)
        {
            Vector2 viewportPosition = Camera.main.WorldToViewportPoint(worldPosition);
            // Vector2 canvasSize = canvasRectTransform.sizeDelta;
            Vector2 canvasSize = new Vector2(transformRoot.rect.width, transformRoot.rect.height);
            // return viewportPosition;
            return new Vector2((viewportPosition.x - 0.5f) * canvasSize.x, (viewportPosition.y - 0.5f) * canvasSize.y);
        }

        #endregion

        #region highlight element

        public List<GameObject> highlightElements = new();
        public GameObject backgroundHighlight;

        public void MakeHighlightElements(GameObject[] targets, TweenPlayer tweenPlayer = null)
        {
            foreach (var t in targets)
            {
                if (t != null)
                {
                    MakeHighlightElement(t,tweenPlayer);
                    
                }
            }
        }
        
        private List<TweenPlayer> _tweenActive = new List<TweenPlayer>();
        private void SetupTween(GameObject gameObject, TweenPlayer tweenPlayer = null)
        {
            if(!tweenPlayer) return;
            var tweenGO = Instantiate(tweenPlayer.gameObject);
            tweenGO.transform.SetParent(gameObject.transform);
            tweenGO.transform.localPosition = Vector3.zero;
            tweenGO.transform.localScale = Vector3.one;
            tweenGO.transform.localRotation = Quaternion.identity;
            var newTween = tweenGO.GetComponent<TweenPlayer>();
            _tweenActive.Add(newTween);
            for (int i = 0; i < newTween.animationCount; i++)
            {
                newTween.GetAnimation(i).setTarget(gameObject.transform);
            }
            tweenGO.gameObject.SetActive(true);
            newTween.Play();
        }

        private void ClearAllTween()
        {
            for (int i = _tweenActive.Count - 1; i >= 0; i--)
            {
                _tweenActive[i].Stop();
                _tweenActive[i].normalizedTime = 0f;
                #if UNITY_EDITOR
                DestroyImmediate(_tweenActive[i]);
                #else
                Destroy(_tweenActive[i]);
                #endif
                _tweenActive.RemoveAt(i);
            }
        }


        public void MakeHighlightElement(GameObject targetTalentGameObject, TweenPlayer tweenPlayer = null)
        {
            SetupTween(targetTalentGameObject, tweenPlayer);
            SetupHighlightElement(targetTalentGameObject);
            if (!backgroundHighlight.activeSelf)
            {
                backgroundHighlight.SetActive(true);
            }
        }

        private void SetupHighlightElement(GameObject o)
        {
            if (o == null) return;
            if (highlightElements.Contains(o)) return;
            highlightElements.Add(o);

            var canvas = o.GetOrAddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = 1007;
        }

        public void ResetAllHighlightElement()
        {
            for (int i = highlightElements.Count - 1; i >= 0; i--)
            {
                var canvas = highlightElements[i].transform.GetComponent<Canvas>();
                Destroy(canvas);
                highlightElements.RemoveAt(i);
            }

            ClearAllTween();

            backgroundHighlight.SetActive(false);
        }

        #endregion


        public void ShowTapToContinue(UnityAction callback)
        {
            OnTapContinue += callback;
            tapToContinueElement.close(true);
            tapToContinueElement.show();
        }

        public void OnTapToContinue()
        {
            tapToContinueElement.close();
            OnTapContinue?.Invoke();
            OnTapContinue = null;
        }
        
        public void ShowBlackCurtain()
        {
            blackCurtain.show();
        }
        
        public void HideBlackCurtain()
        {
            blackCurtain.close();
        }
    }

    [Serializable]
    public class PlayTutEvent
    {
        public bool isStart = true;
        public string tutId;
    }
}