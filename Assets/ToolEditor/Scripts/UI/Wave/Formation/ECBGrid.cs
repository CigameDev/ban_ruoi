using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class ECBGrid : MonoBehaviour
    {
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private GameObject gridItemPrefab;
        [SerializeField] private List<Transform> gridItems;
        [SerializeField] private int rowLength;
        [SerializeField] private int colLength;
        [SerializeField] public TMP_Text txtEnemyName;
        [SerializeField] private Button btnRemove;
        public float spacingX;
        public float spacingY;
        public int enemyCount;

        private const int rows = 7, cols = 7;

        // Start is called before the first frame update
        void Start()
        {
            btnRemove.onClick.AddListener(OnRemoveClicked);
            EventsRegister();
            //EventsListener();
        }

        public void EventsRegister()
        {
            
        }

        public void EventsListener()
        {
            
        }

        public void RemoveListener()
        {

        }

        // Update is called once per frame
        public void GenerateGrid(int rLength = rows, int cLength = cols)
        {
            colLength = cLength;
            rowLength = rLength;
            ClearGrid();
            for (int x = 0; x < colLength; x++)
            {
                for (int y = 0; y < rowLength; y++)
                {
                    var gridItemObj = Instantiate(gridItemPrefab, gridLayout.transform);
                    gridItemObj.SetActive(true);
                }
            }
            RemoveListener();
            EventsListener();
        }

        public void UpdateUI(int col, int row, float sx, float sy, string name, Vector2 cellSize)
        {
            colLength = col;
            rowLength = row;
            spacingX = sx;
            spacingY = sy;
            gridLayout.spacing = new Vector2(spacingX, spacingY);
            gridLayout.constraintCount = colLength;
            
            gridLayout.cellSize = cellSize;
            txtEnemyName.text = name;
            FixSize(cellSize);
        }

        public void ClearGrid()
        {
            IEnumerator enumerator = gridLayout.transform.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    Transform transform = (Transform)enumerator.Current;
                    UnityEngine.Object.Destroy(transform.gameObject);
                }
            }
            finally
            {
                IDisposable disposable;
                if ((disposable = (enumerator as IDisposable)) != null)
                {
                    disposable.Dispose();
                }
            }
            gridItems.Clear();
        }

        private void OnRemoveClicked()
        {
            Destroy(gameObject);
        }

        public void FixSize(Vector2 cellSize)
        {
            var rect = transform.GetComponent<RectTransform>();
            var width = cellSize.x * colLength + spacingX *(colLength + 1);
            var height = cellSize.y * rowLength + spacingY * (rowLength + 1);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
