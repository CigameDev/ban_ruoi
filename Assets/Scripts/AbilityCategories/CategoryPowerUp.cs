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
            case 19:
                Manager.Instance.SetDamage();
                break;
            case 20:
                Manager.Instance.SetAtkSpeedMultiple();
                PlaneController.Instance.SetShoot();
                break;
            case 21:
                Manager.Instance.SetCritical();
                break;
            case 22:
                break;
            case 23:
                Manager.Instance.recoverRate += 0.001f;
                break;
        }
    }
}
