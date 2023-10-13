using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CategoryPowerUp : MonoBehaviour
{
    [SerializeField] private List<int> abilityIds;

    public void ApplyAbility(AbilityItem ability)
    {
        switch (ability.id)
        {
            case 11:
                PlaneController.Instance.AddUpLvItem();
                break;
            case 18:
                break;
            case 19:
                break;
            case 20:
                break;
        }
    }
}
