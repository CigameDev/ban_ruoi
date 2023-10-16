using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeapon
{
    public void DealDamage(Transform target);

    public void SetEvents();

    public void RemoveEvents();

    public void UpdatePool(Transform pool);
}
