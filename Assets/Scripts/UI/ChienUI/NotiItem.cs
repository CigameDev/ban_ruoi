using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotiItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textMesh;

    private void OnEnable()
    {
        Invoke(nameof(HideNoti), GameConst.TIME_DELAY_NOTI);
    }
    public void SetText(string text)
    {
        textMesh.text = text;
    }    

    private void HideNoti()
    {
        this.gameObject.SetActive(false);
    }    


}
