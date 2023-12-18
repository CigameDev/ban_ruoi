using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class PointItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text txtIndex;
        [SerializeField] public TMP_InputField xInput;
        [SerializeField] public TMP_InputField yInput;
        [SerializeField] public TMP_InputField speedInput;
        [SerializeField] private Button btnDelete;

        private int index;
        // Start is called before the first frame update
        void Start()
        {
            btnDelete.onClick.AddListener(DeletePoint);
        }

        public void UpdateUI(Vector3 pointPosition, int i)
        {
            index = i;
            txtIndex.text = $"{i + 1}";
            xInput.text = $"{pointPosition.x}";
            yInput.text = $"{pointPosition.y}";
        }

        public void UpdateSpeed(float speed)
        {
            speedInput.text = $"{speed}";
        }

        void DeletePoint()
        {
            EventDispatcher.TriggerEvent(EventMessages.ON_DELETE_POINT, index);
            Destroy(gameObject);
        }

        public void OnChangePosition()
        {
            var x = xInput.text;
            var y = yInput.text;
            if (string.IsNullOrEmpty(x) || string.IsNullOrEmpty(y)) return;
            Vector3 pointPos = new Vector3(float.Parse(x), float.Parse(y), 0);
            var pointData = new PointData();
            pointData.position = pointPos;
            pointData.speed = float.Parse(speedInput.text);
            pointData.index = index;
            EventDispatcher.TriggerEvent(EventMessages.POINT_CHANGE_POSITION, pointData);
        }
    }
}