using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICharacterEventsListener
{
    public void OnSpawned();
    public void OnHit();

    public void OnDied();

    public void OnDestroy();

    public void OnMoving();

    public void OnStopped();

    public void OnAttacking();

}
