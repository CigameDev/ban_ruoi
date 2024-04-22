using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UBHAngelProjectile : MonoBehaviour
{
    [SerializeField] UbhLinearShot betweenGun;
    [SerializeField] UbhLinearShot leftGun;
    [SerializeField] UbhLinearShot rightGun;


    private void Update()
    {
        leftGun._Angle = betweenGun._Angle;
        rightGun._Angle = betweenGun._Angle;
    }
}
