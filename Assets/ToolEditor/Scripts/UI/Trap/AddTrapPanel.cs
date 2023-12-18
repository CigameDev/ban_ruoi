using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using com.ootii.Messages;

namespace Game02ToolEditor.Wave
{
    public class AddTrapPanel : MonoBehaviour
    {
        [SerializeField] private AddTrapItem itemPrefab;
        [SerializeField] private Transform listItemContainer;
        [SerializeField] private Button btnAddTrap;

        private List<TrapInWave> _trapsInWave = new();
        private int curIndex;
        private Dictionary<int, AddTrapItem> itemsdict = new Dictionary<int, AddTrapItem>();

        private void Awake()
        {
            EventDispatcher.RegisterListener(EventMessages.UPDATE_TRAP_IN_WAVE);
            EventDispatcher.RegisterListener(EventMessages.ON_DELETE_TRAP_FROM_WAVE);
        }

        void Start()
        {
            EventDispatcher.AddListener(EventMessages.ON_DELETE_TRAP_FROM_WAVE, OnDeleteTrap);

            btnAddTrap.onClick.AddListener(OnAddTrapToWave);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(() => MapManager.Instance._waveData != null);
            if (MapManager.Instance != null && MapManager.Instance._waveData != null)
            {
                UpdateUIWithData(MapManager.Instance._waveData);
            }
        }

        public void UpdateData(TrapInWave trapInWave)
        {
            var index = _trapsInWave.FindIndex(p => p.index == trapInWave.index);
            if (index > -1)
            {
                _trapsInWave[index] = trapInWave;
            }
            else
            {
                _trapsInWave.Add(trapInWave);
            }
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_TRAP_IN_WAVE, _trapsInWave);
        }

        private void OnDeleteTrap(object data)
        {
            var index = (int)data;
            Destroy(itemsdict[index].gameObject);
            itemsdict.Remove(index);
            var indexInWave = _trapsInWave.FindIndex(p => p.index == index);
            _trapsInWave.RemoveAt(indexInWave);
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_TRAP_IN_WAVE, _trapsInWave);
        }

        private void OnAddTrapToWave()
        {
            var item = Instantiate(itemPrefab, listItemContainer);
            item.gameObject.SetActive(true);
            var listItem = item.GetComponent<AddTrapItem>();
            curIndex++;
            itemsdict[curIndex] = listItem;
            listItem.UpdateUI(curIndex);
        }

        private void UpdateUIWithData(WaveData waveData)
        {
            if (waveData.listTraps == null || waveData.listTraps.Count <= 0) return;
            _trapsInWave = waveData.listTraps;
            for (var i = 0; i < _trapsInWave.Count; i++)
            {
                var tInWave = _trapsInWave[i];
                var item = Instantiate(itemPrefab, listItemContainer);
                item.gameObject.SetActive(true);
                var listItem = item.GetComponent<AddTrapItem>();
                itemsdict[tInWave.index] = listItem;
                curIndex = tInWave.index;
                listItem.UpdateUIWithData(tInWave);
            }
        }

    }
}