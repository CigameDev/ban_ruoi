using com.ootii.Messages;
using SpaceShip.Equipment;
using Spine.Unity;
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

        public MeshRenderer renderer;

        public EffectItem item;
        public DropItemConfig itemConfig;

        public DropItemConfig dropItemConfig;

        public LayerMask layerPlayer;

        public DropEquipmentSO dropEquipmentSO;

        private bool isEndWave;

        private SkeletonAnimation skeAnim;
        [SpineSkin] public string goldSkin;
        [SpineSkin] public string hpSkin;
        [SpineSkin] public string missleSkin;
        [SpineSkin] public string powerUpSkin;

        public List<GameObject> rarityGlows;

        private void Awake()
        {
            skeAnim = GetComponentInChildren<SkeletonAnimation>();
        }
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

        public void UpdateItemData(EffectItem _item, DropItemConfig _itemConfig)
        {
            item = _item;
            itemConfig = _itemConfig;
            renderer.enabled = true;
            iconParent.gameObject.SetActive(false);
            if (item.dropType == ItemDropType.Gold)
            {
                SetSkin(goldSkin);
                float randomStartTime = UnityEngine.Random.Range(0f, 1f);
                skeAnim.AnimationState.GetCurrent(0).TrackTime = randomStartTime;
            }    
            else if(item.dropType == ItemDropType.MiniHP || item.dropType == ItemDropType.MinorHP)
            {
                SetSkin(hpSkin);
            }
            else if(item.dropType == ItemDropType.Missile)
            {
                SetSkin(missleSkin);
            }
            else if(item.dropType == ItemDropType.PowerUp)
            {
                SetSkin(powerUpSkin);
            } else if (item.dropType == ItemDropType.Equipment)
            {
                var rates = GetRarityRate();
                var equipmentData = dropEquipmentSO.GetItemEquipment(rates);
                var dropEquipmentItem = (EffectDropItem)_item.effectController;
                dropEquipmentItem.equipmentItemData = equipmentData;
                UpdateIcon(equipmentData.item.Icon, equipmentData.rarity.ID);
            }
        }

        private Dictionary<string, float> GetRarityRate()
        {
            string[] rates = itemConfig.rarityRate.Split("|");
            Dictionary<string, float> rarityRates = new();
            foreach(string rate in rates)
            {
                string[] keyVal = rate.Split(";");
                rarityRates[keyVal[0]] = float.Parse(keyVal[1]);
            }
            return rarityRates;
        }

        public void UpdateIcon(Sprite _icon, string rarity = "")
        {
            renderer.enabled = false;
            iconParent.gameObject.SetActive(true);
            icon.sprite = _icon;
            var parent = (iconParent as RectTransform);
            if (parent == null) return;
            //icon.transform.localScale = parent.rect.size / _icon.rect.size * _icon.pixelsPerUnit - new Vector2(0.3f, 0.3f);
            for (var i = 0; i < rarityGlows.Count; i++)
            {
                rarityGlows[i].SetActive(false);
            }
            if (!string.IsNullOrEmpty(rarity))
            {
                switch (rarity)
                {
                    case "r_common":
                        rarityGlows[0].SetActive(true);
                        break;
                    case "r_uncommon":
                        rarityGlows[1].SetActive(true);
                        break;
                    case "r_rare":
                        rarityGlows[2].SetActive(true);
                        break;
                    default:
                        rarityGlows[0].SetActive(true);
                        break;
                }
            }
        }

        public void UpdatePosition()
        {
            float x3 = UnityEngine.Random.Range(-5 , 5);
            float y3 = UnityEngine.Random.Range(20, 60);
            float torque = UnityEngine.Random.Range(-4.5f, 4.5f);
            var rigidBody = gameObject.GetComponent<Rigidbody2D>();
            if(rigidBody == null)
            {
                rigidBody = gameObject.AddComponent<Rigidbody2D>();
            }
            rigidBody.AddForce(new Vector2(x3, y3));
            //rigidBody.AddTorque(torque);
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

        private void SetSkin(string  skinName)
        {
            skeAnim.skeleton.SetSkin(skinName);
            skeAnim.skeleton.SetSlotsToSetupPose();
            skeAnim.state.Apply(skeAnim.skeleton);
        }    
    }

}