using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DanielLochner.Assets.SimpleScrollSnap;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class ListFormation : MonoBehaviour
    {
        [SerializeField] private GameObject itemPrefab;
        [SerializeField] private Transform listItemContainer;
        [SerializeField] public TMP_Text txtTotalEnemy;
        [SerializeField] private TMP_Text pageNumber;
        [SerializeField] private SimpleScrollSnap scrollSnap;
        [SerializeField] private TMP_InputField inputTotalFormation;
        [SerializeField] private Button btnReset;

        private List<FormationData> _formations;
        private Dictionary<string, List<FormationData>> groups;
        private Dictionary<int, FormationItem> itemsdict = new Dictionary<int, FormationItem>();
        private int curIndex = 0;
        private List<FormationInWave> _formationsInWave = new();
        private int totalPage = 0;
        // Start is called before the first frame update
        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.SET_FORMATION_FROM_UI);
            EventDispatcher.RegisterListener(EventMessages.UPDATE_FORMATION_IN_WAVE);
            //EventDispatcher.AddListener(EventMessages.LOAD_FORMATION_DATA_COMPLETE, OnDataLoaded);
            inputTotalFormation.onEndEdit.AddListener(OnTotalFormationChange);
            btnReset.onClick.AddListener(OnResetClicked);
            scrollSnap.OnPanelCentered.AddListener(OnScrollCentered);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(()=>DataManagerLocal.Instance.savedFormations != null);
            var savedData = DataManagerLocal.Instance.savedFormations;
            _formations = savedData.formations;
            groups = DataManagerLocal.Instance.formationGroups;
            if (MapManager.Instance != null && MapManager.Instance._waveData != null)
            {
                UpdateUIWithData(MapManager.Instance._waveData);
            }
            else
            {
                OnAddFormationToWave();
            }
        }

        /*void OnDataLoaded(object data)
        {
            var savedData = (SavedFormations)data;
            _formations = savedData.formations;
            
            if(MapManager.Instance != null && MapManager.Instance._waveData != null)
            {
                UpdateUIWithData(MapManager.Instance._waveData);
            } else
            {
                OnAddFormationToWave();
            }
        }*/

        public void OnAddFormationToWave()
        {
            var item = Instantiate(itemPrefab);
            item.SetActive(true);
            var listItem = item.GetComponent<FormationItem>();
           
            curIndex++;
            itemsdict[curIndex] = listItem;
            listItem.UpdateUI(_formations, curIndex, this, groups);
            scrollSnap.Add(item, curIndex - 1);
            totalPage++;

            scrollSnap.GoToPanel(curIndex - 1);
            pageNumber.text = $"{curIndex - 1}/{totalPage}";
        }

        public void UpdateUIWithData(WaveData waveData)
        {
            if (waveData.formations == null|| waveData.formations.Count <= 0) {
                OnAddFormationToWave();
                return; 
            }
            _formationsInWave = waveData.formations;
            
            for(var i = 0; i < _formationsInWave.Count; i++)
            {
                var formation = _formationsInWave[i];
                var item = Instantiate(itemPrefab);
                item.SetActive(true);
                scrollSnap.Add(item, formation.index - 1);
                var panel = scrollSnap.Panels[formation.index - 1];
                var listItem = panel.GetComponent<FormationItem>();
                
                itemsdict[formation.index] = listItem;
                listItem.UpdateUI(_formations, formation.index, this, groups);
                
                curIndex = formation.index;
                listItem.UpdateUIWithData(formation);

                totalPage++;
            }
            inputTotalFormation.text = $"{_formationsInWave.Count}";
            pageNumber.text = $"1/{totalPage}";
        }

        void OnTotalFormationChange(string text)
        {
            var additional = int.Parse(text) - itemsdict.Count;
            for (var i = 0; i < additional; i++)
            {
                OnAddFormationToWave();
            }
        }

        public List<FormationData> GetFormationsData()
        {
            return _formations;
        }

        public void OnResetClicked()
        {
            curIndex = 0;
            inputTotalFormation.text = "1";
            for(int i = itemsdict.Count - 1; i > -1 ; i--)
            {
                scrollSnap.Remove(i);
            }
            itemsdict.Clear();
            OnAddFormationToWave();
        }

        public void UpdateFormationsInWave(FormationInWave formationInwave)
        {
            var index = _formationsInWave.FindIndex(f => f.index == formationInwave.index);
            if (index > -1)
            {
                _formationsInWave[index] = formationInwave;
            }
            else
            {
                _formationsInWave.Add(formationInwave);
            }
            EventDispatcher.TriggerEvent(EventMessages.UPDATE_FORMATION_IN_WAVE, _formationsInWave);
        }

        public void DeleteFormationsInWave(FormationInWave formationInwave)
        {
            var index = _formationsInWave.FindIndex(f => f.index == formationInwave.index);
            if (index > -1)
            {
                
                itemsdict.Remove(formationInwave.index);
                _formationsInWave.RemoveAt(index);
                scrollSnap.Remove(index);
                EventDispatcher.TriggerEvent(EventMessages.UPDATE_FORMATION_IN_WAVE, _formationsInWave);
            }
            
        }

        public void OnScrollCentered(int centeredPanel, int selectedPanel)
        {
            pageNumber.text = $"{centeredPanel + 1}/{totalPage}";
        }

        public List<FormationData> GetListFormationInGroup(string key)
        {
            var list = groups[key];
            return list;
        }
    }
}
