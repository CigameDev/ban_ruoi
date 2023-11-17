using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Game02ToolEditor
{
    [ExecuteInEditMode]

    public class Point : MonoBehaviour
    {
        public bool isFirst;

        public bool isLast;

        public bool isSecond;

        public bool isNearEnd;

        public UnityEvent<Vector3> SecondMoved;

        public UnityEvent<Vector3> NearEndMoved;

        public UnityEvent<Vector3> PointMoved;

        public UnityEvent<Vector3, Vector3> PathMoved;

        public TMP_Text txtNumber;

        public SpriteRenderer pointRenderer;

        [Header("Sprites")]

        public Sprite spriteDefault;

        public Sprite spriteArrow;

        private Vector3 lastPos;

        private bool isDragging;

        public bool isLock;

        public bool isPathHandle;

        // Start is called before the first frame update
        void Start()
        {
            lastPos = transform.position;
        }

        // Update is called once per frame
        void Update()
        {
            if (lastPos != transform.position)
            {
                if (PathMoved != null) PathMoved.Invoke(lastPos, transform.position);
                lastPos = transform.position;
                if (isSecond) SecondMoved.Invoke(lastPos);
                if (isNearEnd) NearEndMoved.Invoke(lastPos);
                PointMoved.Invoke(lastPos);
            }

            if (isDragging  && !isLock)
            {
                var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
                transform.Translate(new Vector3(mousePos.x, mousePos.y, 0f));
            }
        }

        public void UpdatePos(Vector3 newPos)
        {
            transform.position = newPos;
        }

        public void Reset()
        {
            isFirst = false;
            isLast = false;
            isNearEnd = false;
            isSecond = false;
        }

        private void OnMouseDown()
        {
            isDragging = true;
        }

        private void OnMouseUp()
        {
            isDragging = false;
        }

        public void SetNumber(int number)
        {
            if (txtNumber != null) txtNumber.text = $"{number}";
        }

        public void HidePoint()
        {
            if(pointRenderer != null) pointRenderer.gameObject.SetActive(false);
        }

        public void AddArrow(Vector2 pos, Vector2 prevPos)
        {
            pointRenderer.sprite = spriteArrow;
            pointRenderer.transform.DOLocalRotate(new Vector3(0f, 0f, TinhGoc(pos, prevPos) + 0f), 0.1f);
        }

        private float TinhGoc(Vector2 vec2, Vector2 vec1)
        {
            Vector2 to = vec2 - vec1;
            float num = (!(vec2.y < vec1.y)) ? 1f : (-1f);
            return Vector2.Angle(Vector2.right, to) * num;
        }
    }
}