using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MotherShipPanel : PopupBase
{
    [SerializeField] List<MotherShipItem> motherShipItems;


    [HideInInspector] public List<AbilityItem> twoAbi;

    private List<ICardData> twoAbilities = new();

    private void OnEnable()
    {
        Show();
    }

    private void Start()
    {
        
    }

    public void Show()
    {
        Open();
        GetAbilities();
    }
    public void Hide()
    {
        Manager.Instance.ClearAbilitiesList();
        gameObject.SetActive(false);
    }

    private void GetAbilities()
    {
        twoAbi = Manager.Instance.GetAbilitiesMotherShip();
        twoAbilities = twoAbi.Cast<ICardData>().ToList();
        UpdateUI();
    }    

    public void UpdateUI()
    {
        for (var i = 0; i < motherShipItems.Count; i++)
        {
            if(i ==1 && twoAbi[0].id == twoAbi[1].id)
            {
                motherShipItems[i].gameObject.SetActive(false) ;
                continue;
            }
            motherShipItems[i].gameObject.SetActive(true);
            motherShipItems[i].UpdateUI(twoAbilities[i]);

        }
    }
}
