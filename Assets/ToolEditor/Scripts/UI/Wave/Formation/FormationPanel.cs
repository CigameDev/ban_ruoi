using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Game02ToolEditor.Wave
{
    public class FormationPanel : MonoBehaviour
    {
        [SerializeField] private ListFormation listFormation;
        [SerializeField] private Toggle toggleRed;
        [SerializeField] private Toggle toggleBlue;
        [SerializeField] private Toggle toggleGreen;
        [SerializeField] private Toggle toggleYellow;
        [SerializeField] private Toggle togglePurple;

        public EnemyColor curColor = EnemyColor.none;

        // Start is called before the first frame update
        void Start()
        {
            toggleRed.onValueChanged.AddListener((bool isOn) => { if (isOn) curColor = EnemyColor.red; else curColor = EnemyColor.none; });
            toggleBlue.onValueChanged.AddListener((bool isOn) => { if (isOn) curColor = EnemyColor.blue; else curColor = EnemyColor.none; });
            toggleGreen.onValueChanged.AddListener((bool isOn) => { if (isOn) curColor = EnemyColor.green; else curColor = EnemyColor.none; });
            toggleYellow.onValueChanged.AddListener((bool isOn) => { if (isOn) curColor = EnemyColor.yellow; else curColor = EnemyColor.none; });
            togglePurple.onValueChanged.AddListener((bool isOn) => { if (isOn) curColor = EnemyColor.purple; else curColor = EnemyColor.none; });
        }

    }
}