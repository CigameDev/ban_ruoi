using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneSkin : MonoBehaviour
{
    public List<GameObject> listExhausts;
    public AtkParternController atkParternController;

    // Update is called once per frame
    void ShowSkin()
    {
        
    }

    public void ShowExhaust(bool isShow)
    {
        foreach(GameObject exhaust  in listExhausts)
        {
            exhaust.SetActive(isShow);
        }
    }
}
