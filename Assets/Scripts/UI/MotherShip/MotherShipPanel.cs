using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotherShipPanel : PopupBase
{
    [SerializeField] List<MotherShipItem> motherShipItems;


    [HideInInspector] public List<AbilityItem> twoAbi;

    private List<ICardData> twoAbilities = new();


    private void Start()
    {
        
    }

    public void Show()
    {
        Open();
        Manager.Instance.ReRoll();
        StartCoroutine(GetAbilities());
    }
    public void Hide()
    {
        Manager.Instance.ClearAbilitiesList();
        gameObject.SetActive(false);
    }
    private IEnumerator GetAbilities()
    {
        Manager.Instance.GetAbilitiesFromPool2();
        yield return new WaitUntil(() => Manager.Instance.AvailableAbilities().Count == 2);

        twoAbi = Manager.Instance.AvailableAbilities();
        //twoAbilities = twoAbi.Cast<ICardData>().ToList();

        for (int i = 0; i < motherShipItems.Count; i++)
        {
            motherShipItems[i].gameObject.SetActive(true);
        }
        UpdateUI();
    }

    public void UpdateUI()
    {
        for (var i = 0; i < motherShipItems.Count; i++)
        {
            //motherShipItems[i].UpdateUI(threeAbilities[i]);

        }
    }
}
