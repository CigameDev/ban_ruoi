using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Ilumisoft.VisualStateMachine;
using MEC;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityExtensions.Tween;

namespace SpaceShip.UI
{
    public class DialogueCtrl : MonoBehaviour
    {
        public SuperTextMesh textMesh;
        public KeyCode advanceKey = KeyCode.Return;
        public UIElement advanceKeyVisual;
        private Vector3 advanceKeyStartScale = Vector3.one;
        public Vector3 advanceKeyScale = Vector3.one;
        public float advanceKeyTime = 1f;
        public string[] lines;
        private int currentLine = 0;
        private bool startWork = false;
        private bool _isDrawingDone = false;
        private string _girlName;

        public string GirlName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_girlName))
                {
                    _girlName = GameConst.I2_TUTORIAL_GIRL_NAME.ToStringI2();
                }

                return _girlName;
            }
        }

        private bool IsDrawingDone
        {
            get
            {
                return _isDrawingDone;
            }
            set
            {
                Debug.Log($"Set Drawing Done {value}");
                _isDrawingDone = value;
            }
        }
        public bool StartWork
        {
            get => startWork;
            set => startWork = value;
        }
        public StateMachine stateMachine;

        void Start()
        {
            // advanceKeyStartScale = advanceKeyVisual.transform.localScale;
            // Apply();
            advanceKeyVisual.close(true);
        }

        public void CompletedDrawing()
        {
            Debug.Log("I completed reading! Done!");
            if (startWork)
            {
                IsDrawingDone = true;
                advanceKeyVisual.show();
            }
        }

        public void CompletedUnreading()
        {
            Debug.Log("I completed unreading!! Bye!");
            // Apply(); //go to next line
        }

        public void Apply()
        {
            if(!IsDrawingDone) return;
            IsDrawingDone = false;
            advanceKeyVisual.close(true);
            if (currentLine >= lines.Length)
            {
                gameObject.SetActive(false);
                _onCompleted?.Invoke();
                _onCompleted = null;
                return;
            }

            //isDoneFading = false;
            textMesh.Text = string.Format(lines[currentLine],GirlName) ; //invoke accessor so rebuild() is called
            currentLine++; //move to next line of dialogue...
        }

        void Update()
        {
            /*if (Input.GetKey(advanceKey))
            {
                advanceKeyVisual.transform.localScale = advanceKeyScale; //scale key if held
            }
            else
            {
                advanceKeyVisual.transform.localScale = Vector3.Lerp(advanceKeyVisual.transform.localScale,
                    advanceKeyStartScale, Time.deltaTime * advanceKeyTime);
            }

            if (Input.GetKeyDown(advanceKey))
            {
                PressedAdvanceKey();
            }

            if (Input.GetKeyUp(advanceKey))
            {
                textMesh.RegularRead(); //return to normal reading speed, if possible.
            }*/
        }

        public void PressedAdvanceKey()
        {
            Apply(); //go to next line
            /*if (textMesh.reading)
            {
                //is text being read out, and player has lifted up the key in this block of text?
                textMesh.SpeedRead(); //show all text, or speed up
            }

            if (!textMesh.reading && !textMesh.unreading)
            {
                //call Continue(), if no need to continue, advance to next box. only when button is pressed, too
                if (!textMesh.Continue())
                {
                    textMesh.UnRead();
                }
                else
                {
                    Debug.Log("CONTINUING NOW");
                }
            }*/
        }

        private UnityAction _onCompleted;

        public void ShowData(string[] content, UnityAction onCompleted)
        {
            lines = content;
            currentLine = 0;
            _onCompleted += onCompleted;
            textMesh.Text = string.Empty;
            gameObject.SetActive(true);
            advanceKeyVisual.close(true);
            startWork = false;
            IsDrawingDone = true;
            stateMachine.ForceEnterState("start");
        }
    }
}