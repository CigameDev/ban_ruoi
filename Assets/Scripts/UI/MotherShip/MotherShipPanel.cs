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
        //Manager.Instance.ReRoll();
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
            motherShipItems[i].UpdateUI(twoAbilities[i]);

        }
    }
}
