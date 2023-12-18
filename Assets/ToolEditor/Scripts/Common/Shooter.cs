using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour
{
	[SerializeField] private UbhShotCtrl shotCtrl;

    private void OnEnable()
    {
        shotCtrl.StartShotRoutine();
    }


    public void DestroyShooter()
	{
        shotCtrl.StopShotRoutine();
        base.gameObject.Recycle();
	}
}
