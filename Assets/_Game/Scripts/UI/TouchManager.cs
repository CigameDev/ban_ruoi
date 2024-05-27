using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.UI
{
	public class TouchManager : MonoBehaviour
	{
        [SerializeField] GameObject clickVfx;
        private List<GameObject> clickVfxs = new List<GameObject>();
        private Camera cam;
        private void Awake()
        {
            cam = Camera.main;
        }
        private void Update()
        {
            if(Input.GetMouseButtonDown(0))
            {
                SpawnClickVfx();
            }
        }

        private void SpawnClickVfx()
        {
            if (!clickVfx)
            {
                Debug.Log("thieu vfx");
                return;
            }
            for (int i = 0; i < clickVfxs.Count; i++)
            {
                if (clickVfxs[i].activeSelf == false)
                {
                    clickVfxs[i].SetActive(true);
                    clickVfxs[i].transform.position = GetMousePosition();
                    return;
                }
            }
            GameObject click = Instantiate(clickVfx, GetMousePosition(), Quaternion.identity,this.transform);
            clickVfxs.Add(click);
        }

        private Vector2 GetMousePosition()
        {
            return cam.ScreenToWorldPoint(Input.mousePosition);
        }
    }
	
}