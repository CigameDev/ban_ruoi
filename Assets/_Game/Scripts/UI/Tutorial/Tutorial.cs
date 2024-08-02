using System.Collections.Generic;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.UI
{
    [CreateAssetMenu(fileName = "Tutorial", menuName = "Tutorial/TutorialSO")]
    public class Tutorial : ScriptableObject
    {
        public int order;
        [SerializeReference] public ICondition conditionActive;
        [Required] public string tutId;
        private TutorialManager _tutorialManager;
        public PlayerDataVariable playerDataVariable;
        public TutorialManager TutorialManager => _tutorialManager;
        [ListDrawerSettings(ShowIndexLabels = true,ListElementLabelName = "Label",NumberOfItemsPerPage = 30)]
        [SerializeReference] private List<ITutorialStep> _tutorialSteps;
        private bool _isPlaying;

        private int _indexStep = -1;

        public void OnInit(TutorialManager tutorialManager)
        {
            _tutorialManager = tutorialManager;
            _isPlaying = false;
            if (!IsTutDone())
            {
                Reset();
                if (!IsCanPlay() && conditionActive != null)
                {
                    conditionActive?.UnRegisterConditionChanged(OnConditionStateChanged);
                    conditionActive.RegisterListenConditionChanged(OnConditionStateChanged);
                }
            }
        }

        public void OnDeActive()
        {
            conditionActive?.UnRegisterConditionChanged(OnConditionStateChanged);
        }

        public void OnActive()
        {
            if (!IsTutDone())
            {
                if (!IsCanPlay() && conditionActive != null)
                {
                    conditionActive?.UnRegisterConditionChanged(OnConditionStateChanged);
                    conditionActive.RegisterListenConditionChanged(OnConditionStateChanged);
                }
            }
        }

        private void OnConditionStateChanged()
        {
            _tutorialManager.OnTutAvailableChanged(this);
        }

        public bool IsTutDone()
        {
            return playerDataVariable.Value.DoneTuts.IndexOf(tutId) >= 0 ||
                   playerDataVariable.Value.DoneTuts.IndexOf("all") >= 0;
        }

        [Button]
        public void Reset()
        {
            foreach (var step in _tutorialSteps)
            {
                step.Reset(this);
            }
        }

        [Button]
        public void Play()
        {
            Debug.Log($"Tut {tutId} play");
            _isPlaying = true;
            conditionActive?.UnRegisterConditionChanged(OnConditionStateChanged);
            playerDataVariable.Value.DoneTuts.Remove(tutId);
            _indexStep = 0;
            PlayCurrentStep();
        }

        public void Stop()
        {
            if (_isPlaying)
            {
                _isPlaying = false;
                if (_indexStep >= 0 && _indexStep < _tutorialSteps.Count)
                {
                    _tutorialSteps[_indexStep].Stop();
                }
            }
        }

        public void PlayNextStep()
        {
            Debug.Log($"PlayNextStep {tutId} : {_indexStep}");
            _indexStep++;
            PlayCurrentStep();
        }

        private void PlayCurrentStep()
        {
            Debug.Log($"PlayCurrentStep {_tutorialSteps.Count}/{_indexStep}");
            if (_tutorialSteps.Count > _indexStep)
            {
                Debug.Log($"PlayCurrentStep {_tutorialSteps[_indexStep]}");
                if (_tutorialSteps[_indexStep] != null)
                {
                    Debug.Log($"PlayCurrentStep {_tutorialSteps[_indexStep].IsNeedPlay(this)}");
                    if (_tutorialSteps[_indexStep].IsNeedPlay(this))
                    {
                        Debug.Log($"Tut {tutId} play step {_indexStep + 1}");
                        _tutorialSteps[_indexStep].Play(this);
                        return;
                    }
                }

                Debug.Log($"PlayCurrentStep PlayNextStep");
                PlayNextStep();
                return;
            }

            EndTut();
        }

        public void EndTut()
        {
            Debug.Log($"Tut {tutId} end tut");
            Stop();
            _tutorialManager.OnTutEnd();
        }

        public bool IsCanPlay()
        {
            if (IsTutDone()) return false;
            if (conditionActive != null)
            {
                (conditionActive as IConditionInfoCheck)?.SetInfoCheck(this);
                return conditionActive.IsMeetCondition();
            }
            return true;
        }

        public void SaveTutDone()
        {
            playerDataVariable.Value.DoneTuts.Add(tutId);
            playerDataVariable.Raise();
        }

        public void MakeTutUnDone()
        {
            playerDataVariable.Value.DoneTuts.Remove(tutId);
        }
    }
}