using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AtkParternController : MonoBehaviour
{
    public bool canShoot;
    public List<UbhShotCtrl> listShotCtrls;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public virtual void UpdateLevel(int level)
    {
        
    }

    public void SetShoot(bool can = true)
    {
        canShoot = can;
        foreach(UbhShotCtrl shotCtrl in listShotCtrls)
        {
            if (!shotCtrl.gameObject.activeInHierarchy) continue;
            if (can) shotCtrl.StartShotRoutine();
            else shotCtrl.StopShotRoutine();
        }
    }
}
