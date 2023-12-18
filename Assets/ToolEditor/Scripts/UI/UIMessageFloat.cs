using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMessageFloat : MonoBehaviour
{
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private Image _imgBackground;
    [SerializeField] private TMP_Text _txtContent;
    private string _content;

    [Header("Anim settings")]
    [SerializeField]
    private bool _isComplete = true;

    // [SerializeField] private float _defaultYPos = 300f;
    // [SerializeField] private float _targetOutYPos = 800f;
    [SerializeField] private Vector3 _defaultPos;
    [SerializeField] private Vector3 _targetOutPos;
    [SerializeField] private float _comeInDuration = 0.25f;
    [SerializeField] private float _comeInFade = 0.75f;
    [SerializeField] private float _holdDuration = 1f;
    [SerializeField] private float _comeOutDuration = 0.3f;

    private void Awake()
    {
        if (_rectTransform == null) _rectTransform = GetComponent<RectTransform>();
    }

    public bool CanShow(string content)
    {
        return _isComplete && !gameObject.activeSelf && content != _content;
    }

    public bool IsShowing(string content)
    {
        return content == _content;
    }

    // private void Update() {
    // 	#if UNITY_EDITOR
    // 	if(UnityEngine.Input.GetKeyDown(KeyCode.L)) {
    // 		Show("This is test text!");
    // 	}
    // 	#endif
    // }

    public void Show(string content)
    {
        Reset();
        _txtContent.gameObject.SetActive(false);
        _content = content;
        _txtContent.text = content;
        _txtContent.gameObject.SetActive(true);
        // _txtContent.ForceMeshUpdate();
        gameObject.SetActive(true);
        DoAnimation(true);
    }

    private void DoAnimation(bool force = false)
    {
        if (!force && !_isComplete) return;
        _isComplete = false;
        Reset();
        _imgBackground.DOFade(_comeInFade, _comeInDuration).SetUpdate(true);
        _txtContent.DOFade(1f, _comeInDuration).SetUpdate(true);
        transform.DOScale(1f, _comeInDuration).SetUpdate(true).OnComplete(() => {
            _rectTransform.DOAnchorPos3D(Vector3.zero, _holdDuration).SetUpdate(true).OnComplete(() => {
                _imgBackground.DOFade(0f, _comeOutDuration).SetUpdate(true);
                _txtContent.DOFade(0f, _comeOutDuration).SetUpdate(true);
                _rectTransform.DOAnchorPos3D(_targetOutPos, _comeOutDuration).SetUpdate(true).OnComplete(() => {
                    _isComplete = true;
                    _content = "";
                    gameObject.SetActive(false);
                    GameServiceManager.Instance.HideBgOverlay();
                });
            });
        });
    }

    private void Reset()
    {
        transform.DOKill(true);
        transform.DOScale(0.2f, 0f).SetUpdate(true);
        _rectTransform.DOAnchorPos3D(_defaultPos, 0f).SetUpdate(true);
        _imgBackground.enabled = true;
        _txtContent.enabled = true;
    }
}
