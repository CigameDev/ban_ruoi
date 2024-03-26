using com.ootii.Messages;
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

        public Transform iconParent;

        public SpriteRenderer icon;

        public EffectItem item;

        public DropItemConfig dropItemConfig;

        public LayerMask layerPlayer;

        private bool isEndWave;

        // Start is called before the first frame update
        void Start()
        {
        }

        private void OnEnable()
        {
            _accumTime = 0f;
            speed = 3f;
            var rigidBody = gameObject.GetComponent<Rigidbody2D>();
            if (rigidBody != null)
            {
                rigidBody.gravityScale = 1f;
            }

            MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        }

        private void OnDisable()
        {
            MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
            isEndWave = false;
        }

        private void OnWaveEnd(IMessage rMessage)
        {
            isEndWave = true;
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

        private void FixedUpdate()
        {
            Collider2D collider2D = Physics2D.OverlapCircle(base.transform.position, 1f, layerPlayer);
            if (collider2D != null)
            {
                base.transform.position = Vector2.Lerp(base.transform.position, collider2D.transform.position, 10f / Vector3.Distance(base.transform.position, collider2D.transform.position) * Time.deltaTime);
            }

            if (isEndWave)
            {
                base.transform.position = Vector2.Lerp(base.transform.position, PlaneController.Instance.transform.position, 10f / Vector3.Distance(base.transform.position, PlaneController.Instance.transform.position) * Time.deltaTime);
            }
        }

        public void UpdateItemData(EffectItem _item)
        {
            item = _item;
        }

        public void UpdateIcon(Sprite _icon)
        {
            icon.sprite = _icon;
            var parent = (iconParent as RectTransform);
            if (parent == null) return;
            icon.transform.localScale = parent.rect.size / _icon.rect.size * _icon.pixelsPerUnit - new Vector2(0.3f, 0.3f);
        }

        public void UpdatePosition()
        {
            float x3 = UnityEngine.Random.Range(-20 , 20);
            float y3 = UnityEngine.Random.Range(20, 50);
            float torque = UnityEngine.Random.Range(-4.5f, 4.5f);
            var rigidBody = gameObject.GetComponent<Rigidbody2D>();
            if(rigidBody == null)
            {
                rigidBody = gameObject.AddComponent<Rigidbody2D>();
            }
            rigidBody.AddForce(new Vector2(x3, y3));
            rigidBody.AddTorque(torque);
            rigidBody.gravityScale = 0.1f;
            speed = 0;
        }

        protected void OnTriggerEnter2D(Collider2D c)
        {
            if (c.CompareTag("OutZone"))
            {
                if(dropItemConfig.redropCounter != null)
                {
                    dropItemConfig.redropCounter.SetAllowCount(true);
                }
                base.gameObject.Recycle();
            }
        }
    }

}