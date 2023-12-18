using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game02ToolEditor
{
    public class PreviewPanel : MonoBehaviour
    {
        private bool isOn = false;
        public PlaneController player;
        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.AddListener("PREVIEW_PATH", EnablePreview);
        }

        // Update is called once per frame
        void EnablePreview(object data)
        {
            isOn = !isOn;
        }

        private void OnEnable()
        {
            if(player != null) player.OnStart();
        }
    }
}