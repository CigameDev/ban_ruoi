using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ItemDrop : MonoBehaviour
    {
        public float speed = 1f;

        public float timeAlive = 5f;

        public float _accumTime = 0;

        public SpriteRenderer icon;

        public BaseAbstractItem item;

        // Start is called before the first frame update
        void Start()
        {
        }

        private void OnEnable()
        {
            _accumTime = 0f;
        }

        // Update is called once per frame
        void Update()
        {
            _accumTime += Time.deltaTime;
            if (_accumTime >= timeAlive)
            {
                gameObject.Recycle();
            }
            transform.position = (Vector2)transform.position + Vector2.down * (speed * Time.deltaTime);
            
            
        }

        public void UpdateItemData(BaseAbstractItem _item)
        {
            item = _item;
        }

        public void UpdateIcon(Sprite _icon)
        {
            icon.sprite = _icon;
        }

    }
}