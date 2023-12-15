using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game02ToolEditor
{
    public class FormationListUI : MonoBehaviour
    {
        public TMP_InputField inputSearch;

        [SerializeField] private FormationItem formationItemPrefab;
        [SerializeField] private Transform formationItemContainer;
        [SerializeField] private Toggle toggleSortByName;

        private List<FormationItem> formationItems = new List<FormationItem>();
        private List<FormationData> _formations;
        void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.SET_FORMATION_FROM_UI);
            EventDispatcher.AddListener(EventMessages.LOAD_FORMATION_DATA_COMPLETE, OnDataLoaded);
            toggleSortByName.onValueChanged.AddListener(OnSortByName);
            StartCoroutine("LoadData");
        }

        IEnumerator LoadData()
        {
            yield return new WaitUntil(() => DataManagerLocal.Instance.savedFormations != null);
            var formationData = DataManagerLocal.Instance.savedFormations;
            UpdateUI(formationData.formations);
        }

        private void OnEnable()
        {
            if(DataManagerLocal.Instance != null && DataManagerLocal.Instance.savedFormations != null && DataManagerLocal.Instance.savedFormations.formations != null) UpdateUI(DataManagerLocal.Instance.savedFormations.formations);
        }

        // Update is called once per frame
        internal void UpdateUI(List<FormationData> formations, bool sortByName = false)
        {
            _formations = formations;
            if (formations == null) return;
            for (int i = 0; i < formations.Count; i++)
            {
                if (formationItems.Count <= i)
                {
                    var formationItemObj = Instantiate(formationItemPrefab, formationItemContainer);
                    formationItemObj.gameObject.SetActive(true);
                    if (formationItemObj.TryGetComponent(out FormationItem formationItem))
                    {
                        formationItems.Add(formationItem);
                        formationItem.UpdateUI(formations[i]);
                    }
                }
                else
                {
                    formationItems[i].UpdateUI(formations[i]);
                }
            }

            if (sortByName)
            {
                formationItems = formationItems.OrderBy(m => m.GetFormationData().name).ToList();
                var i = 0;
                foreach (FormationItem item in formationItems)
                {
                    item.transform.SetSiblingIndex(i);
                    i++;
                }
            }
        }

        public void UpdateNewItem(FormationData formation)
        {
            var formationItemObj = Instantiate(formationItemPrefab, formationItemContainer);
            formationItemObj.gameObject.SetActive(true);
            formationItemObj.transform.SetSiblingIndex(0);
            if (formationItemObj.TryGetComponent(out FormationItem formationItem))
            {
                formationItems.Insert(0, formationItem);
                formationItem.UpdateUI(formation);
                formationItem.SetItemActive();
            }
        }

        public void UpdateItemUI(FormationData formation)
        {
            var item = formationItems.Find(p => p.GetFormationData().id == formation.id);
            item.UpdateUI(formation);
        }

        public void RemoveFormation(FormationData formation)
        {
            var found = formationItems.FindIndex(p => p.GetFormationData().id == formation.id);
            Destroy(formationItems[found].gameObject);
            formationItems.RemoveAt(found);
        }

        void OnDataLoaded(object data)
        {
            var formationData = (SavedFormations)data;
            UpdateUI(formationData.formations);
        }

        public void Search()
        {
            string searchText = inputSearch.text;
            int textLength = searchText.Length;
            foreach (FormationItem ele in formationItems)
            {
                var name = ele.GetFormationData().name;
                if (textLength <= name.Length && searchText.ToLower() == name.Substring(0, textLength).ToLower() || name.Contains(searchText))
                {
                    ele.gameObject.SetActive(true);
                }
                else
                {
                    ele.gameObject.SetActive(false);
                }
            }
        }

        public void UnSelectFormations()
        {
            for (var i = 0; i < formationItems.Count; i++)
            {
                formationItems[i].SetItemActive(false);
            }
        }

        public void SetFormation(FormationData formationData)
        {
            EventDispatcher.TriggerEvent(EventMessages.SET_FORMATION_FROM_UI, formationData);
        }

        public void RemoveAt(int id)
        {
            var found = formationItems.FindIndex(p => p.GetFormationData().id == id);
            Destroy(formationItems[found].gameObject);
            formationItems.RemoveAt(found);
        }

        public void UnSelect()
        {
            for (var i = 0; i < formationItems.Count; i++)
            {
                formationItems[i].SetItemActive(false);
            }
        }

        public void OnSortByName(bool isCheck)
        {
            UpdateUI(_formations, isCheck);
        }
    }
}