using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AudioManager
{
    public class AudioLifeTime : MonoBehaviour
    {
        protected AudioSource source;
        private void Awake()
        {
            source = GetComponent<AudioSource>();
        }

        private void LateUpdate()
        {
            if (!source.isPlaying)
            {
              Destroy();
            }
        }

        void Destroy()
        {
            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
        
        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}