using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game02ToolEditor { 
    public class AtkParternList : MonoBehaviour
    {
        [SerializeField] private GameObject atkParternItemPrefab;
        [SerializeField] private Transform atkParternContainer;
        [SerializeField] private Button btnAddPartern;

        private Dictionary<int, AtkParternItem> itemsdict = new Dictionary<int, AtkParternItem>();
        private int curIndex;
        private List<AttackPartern> _atkParterns = new();

        private void Awake()
        {
            EventDispatcher.RegisterListener(EventMessages.UPDATE_ATTACK_PARTERN_IN_WAVE);
        }

        private void Start()
        {
            btnAddPartern.onClick.AddListener(OnAddParternClicked);
            UpdateWithData();
        }

        void UpdateUI()
        {
            var atkParternItemObj = Instantiate(atkParternItemPrefab, atkParternContainer);
            atkParternItemObj.gameObject.SetActive(true);
            atkParternItemObj.transform.SetSiblingIndex(0);
            if (atkParternItemObj.TryGetComponent(out AtkParternItem atkParternItem))
            {
                curIndex++;
                itemsdict[curIndex] = atkParternItem;
                atkParternItem.UpdateUI(curIndex);
                //atkParternItem.SetItemActive();
            }
        }

        void UpdateWithData()
        {
            var _wave = MapManager.Instance._waveData;
            if(_wave != null && _wave.attackParterns != null)
            {
                _atkParterns = _wave.attackParterns;
                for (var i = 0; i < _wave.attackParterns.Count; i++)
                {
                    var attackParternData = _wave.attackParterns[i];
                    var atkParternItemObj = Instantiate(atkParternItemPrefab, atkParternContainer);
                    atkParternItemObj.gameObject.SetActive(true);
                    if (atkParternItemObj.TryGetComponent(out AtkParternItem atkParternItem))
                    {
                        itemsdict[attackParternData.index] = atkParternItem;
                        atkParternItem.UpdateUI(attackParternData.index);
                        atkParternItem.UpdateUIWithData(attackParternData, attackParternData.index);
                        curIndex = attackParternData.index;
                    }
                }
            }
        }

        private void OnAddParternClicked()
        {
            UpdateUI();
        }

        public void UpdateData(AttackPartern atkParternData)
        {
            var index = _atkParterns.FindIndex(a => a.index == atkParternData.index);
            if (index > -1)
            {
                _atkParterns[index] = atkParternData;
            }
            else
            {
                _atkParterns.Add(atkParternData);
            }
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_ATTACK_PARTERN_IN_WAVE, _atkParterns);
        }

        public List<AttackPartern> GetAttackParterns()
        {
            return _atkParterns;
        }

        public void OnDeleteAtkPartern(int index, AttackPartern atkParternData)
        {
            Destroy(itemsdict[index].gameObject);
            itemsdict.Remove(index);
            var dataIndex = _atkParterns.FindIndex(a => a.index == atkParternData.index);
            if (dataIndex > -1)
            {
                _atkParterns.RemoveAt(dataIndex);
            }
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_ATTACK_PARTERN_IN_WAVE, _atkParterns);
        }
    }
}
