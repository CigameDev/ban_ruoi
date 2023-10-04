using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

[Serializable]
[CreateAssetMenu(fileName = "InputValidator - GridInput.asset", menuName = "TextMeshPro/Input Validators/GridInput", order = 100)]
public class GridInputValidator : TMP_InputValidator
{
    public override char Validate(ref string text, ref int pos, char ch)
    {
        if (text.Length > 0) {
            Debug.Log(text.Length);
            return '\0'; 
        }
        if (ch >= '7' && ch <= '9' && pos < 1)
        {
            text = text.Insert(pos, ch.ToString());
            pos++;
            Debug.Log(pos);
            return ch;
        }
        if(pos >= 1)
        {
            Debug.Log(pos);
            return '\0';
        }
        text = text.Insert(0, "7");
        return '\0';
    }
}
