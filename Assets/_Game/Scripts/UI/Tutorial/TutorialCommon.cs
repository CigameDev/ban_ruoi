using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MEC;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.UI;
using UnityExtensions.Tween;
using LogicUtils = LoogLib.Utils.LogicUtils;
using Object = UnityEngine.Object;

namespace SpaceShip.UI
{
    public class TutorialCommon
    {
    }

    public interface ITutorialStep
    {
        string Label { get; }
        void Play(Tutorial tutorial);
        void Reset(Tutorial tutorial);

        bool IsNeedPlay(Tutorial tutorial);
        void Stop();
    }

    public interface IConditionStep
    {
        bool IsNeedPlay(Tutorial tutorial);
    }
    

    public interface ITuTAction
    {
        void Action(ITutorialStep tutorialStep);
        void StopAction(TutActions tutActions);
    }

    [System.Serializable]
    public abstract class BaseTutStep : ITutorialStep
    {
        public bool disable;
        public bool hasAction;

        [SerializeReference] [ShowIf("hasAction")]
        public ITuTAction[] actions;

        [SerializeReference] public IConditionStep conditionStep;
        protected Tutorial _tutorial;
        protected TutorialManager TutorialManager => _tutorial.TutorialManager;


        public virtual string Label => disable ? "Disabled" :  "";

        public virtual void Play(Tutorial tutorial)
        {
            _tutorial = tutorial;
            if (hasAction)
            {
                foreach (var a in actions)
                {
                    a.Action(null);
                }
            }
        }

        public abstract void Reset(Tutorial tutorial);

        public bool IsNeedPlay(Tutorial tutorial)
        {
            return !disable && (conditionStep == null || conditionStep.IsNeedPlay(tutorial));
        }

        public abstract void Stop();

        protected virtual void EndTut()
        {
            if (hasAction)
            {
                foreach (var a in actions)
                {
                    a.StopAction(null);
                }
            }

            TutorialManager.HideHand();
            _tutorial.PlayNextStep();
        }
    }

    [System.Serializable]
    public class TutActions : BaseTutStep
    {
        [SerializeReference] protected ITuTAction[] touchActions;
        protected int indexAction;
        public bool isPlayStart = false;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            if (isPlayStart)
            {
                indexAction = 0;
                PlayCurrentAction();
            }
        }

        protected void PlayCurrentAction()
        {
            if (touchActions.Length > indexAction)
            {
                touchActions[indexAction].Action(this);
                return;
            }

            EndTut();
        }

        public void OnNextAction()
        {
            indexAction++;
            PlayCurrentAction();
        }

        public override void Reset(Tutorial tutorial)
        {
            for (int i = touchActions.Length - 1; i >= 0; i--)
            {
                if (touchActions[i] is IResetAble resetAction) resetAction.Reset();
            }
        }

        public override void Stop()
        {
            if (touchActions.Length > indexAction)
            {
                touchActions[indexAction].StopAction(this);
            }
        }
    }

    [System.Serializable]
    public class ShowTapToContinue : BaseTutStep
    {
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            TutorialManager.ShowTapToContinue(OnTap);
        }

        private void OnTap()
        {
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }


    [System.Serializable]
    public class ShowHandAtGoAddress : TutActions
    {
        public GameObjectVariable targetAddress;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);

            TutorialManager.ShowBlockInput();
            if (LogicUtils.IsScriptAddressNull(targetAddress))
            {
                targetAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
            base.Reset(tutorial);
            tutorial.TutorialManager?.HideHand();
        }

        private void OnValueChanged()
        {
            TutorialManager.HideBlockInput();
            targetAddress.RemoveListener(OnValueChanged);
            TutorialManager.ShowHandAtTarget(targetAddress.Value, () => { OnPress(); });
        }

        private void OnPress()
        {
            indexAction = 0;
            if (touchActions != null)
            {
                PlayCurrentAction();
            }
        }
    }

    public interface IResetAble
    {
        public void Reset();
    }

    [System.Serializable]
    public class ShowHandPressButton : BaseTutStep
    {
        public GameObjectVariable targetContentAddress;
        private Button targetBtn;
        public bool searchIncludeHolder = false;
        public float delayFindBtn = 0.5f;
        public string floatDialogMessage;
        [SerializeReference] private IFindButton findButton;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            TutorialManager.ShowBlockInput();
            if (LogicUtils.IsScriptAddressNull(targetContentAddress))
            {
                targetContentAddress.AddListener(OnValueChanged);
            }
            else
            {
                OnValueChanged();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
            (findButton as IResetAble)?.Reset();
        }

        public override void Stop()
        {
            targetContentAddress?.RemoveListener(OnValueChanged);
        }

        private void OnValueChanged()
        {
            targetContentAddress.RemoveListener(OnValueChanged);
            if (delayFindBtn > 0)
            {
                TutorialManager.StartCoroutine(TutorialManager.DoDelayAction(delayFindBtn, () =>
                {
                    TutorialManager.HideBlockInput();
                    ShowHand();
                }));
            }
            else
            {
                TutorialManager.HideBlockInput();
                ShowHand();
            }
        }

        private void ShowHand()
        {
            if (findButton != null)
            {
                targetBtn = findButton.Find(targetContentAddress.Value);
            }
            else
            {
                targetBtn = (searchIncludeHolder
                        ? targetContentAddress.Value
                        : targetContentAddress.Value.transform.GetChild(0).gameObject).GetComponentsInChildren<Button>()
                    .FirstOrDefault(x => x.gameObject.activeInHierarchy);
            }

            if (targetBtn == null)
            {
                Debug.LogError("Tut Step ShowHandPressButton not found button");
            }

            if (!string.IsNullOrEmpty(floatDialogMessage))
            {
                TutorialManager.floatPopupCtrl.ShowData(floatDialogMessage, targetBtn.transform);
            }

            TutorialManager.ShowHandAtTarget(targetBtn.gameObject, () => { OnPress(); });
        }

        private void OnPress()
        {
            targetBtn.onClick.Invoke();
            TutorialManager.floatPopupCtrl.Hide();
            EndTut();
        }
    }

    public interface IFindButton : IFindUITarget
    {
        Button Find(GameObject goRoot);
    }

    [Serializable]
    public class FindButtonCommon : IFindButton
    {
        public GameObjectVariable rootAddress;

        public GameObject Find()
        {
            return Find(rootAddress.Value).gameObject;
        }

        public Button Find(GameObject goRoot)
        {
            return goRoot.GetComponentInChildren<Button>();
        }
    }

    public interface IFindUITarget
    {
        GameObject Find();
    }

    [System.Serializable]
    public class TutSaveDone : BaseTutStep
    {
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            tutorial.SaveTutDone();
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
            tutorial.MakeTutUnDone();
        }

        public override void Stop()
        {
        }
    }


    [System.Serializable]
    public class TutUnlockFeature : BaseTutStep, MMEventListener<FeatureUnLock>
    {
        [Required] public string featureId;
        private bool _isDone;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            _isDone = false;
            MMEventManager.AddListener(this);
            MMEventManager.TriggerEvent(new DoUnlockFeature()
            {
                idFeature = featureId
            });
        }

        public override void Reset(Tutorial tutorial)
        {
            tutorial.playerDataVariable.Value.UnlockedFeatures.Remove(featureId);
        }

        public override void Stop()
        {
            MMEventManager.RemoveListener(this);
        }

        private void OnUnlockDone()
        {
            EndTut();
        }

        public void OnMMEvent(FeatureUnLock eventType)
        {
            if (eventType.idFeature == featureId && !_isDone)
            {
                _isDone = true;
                MMEventManager.RemoveListener(this);
                OnUnlockDone();
            }
        }
    }

    [System.Serializable]
    public class WaitStep : BaseTutStep
    {
        public float timeWait;
        private Coroutine _corouWait;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            TutorialManager.ShowBlockInput();
            _corouWait = TutorialManager.StartCoroutine(WaitForTime());
            // Timing.CallDelayed(timeWait, Segment.RealtimeUpdate, () =>
            // {
            //     TutorialManager.HideBlockInput();
            //     EndTut();
            // });
        }

        private IEnumerator WaitForTime()
        {
            yield return new WaitForSecondsRealtime(timeWait);
            TutorialManager.HideBlockInput();
            _corouWait = null;
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            if (_corouWait != null)
            {
                TutorialManager.StopCoroutine(_corouWait);
                TutorialManager.HideBlockInput();
                _corouWait = null;
            }
        }
    }

    [System.Serializable]
    public class WaitClaimReward : BaseTutStep, MMEventListener<RewardClaimEvent>
    {
        public bool isBlock = false;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            Debug.Log("WaitClaimReward Play");
            if (isBlock)
                TutorialManager.ShowBlockInput();
            MMEventManager.AddListener(this);
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
            MMEventManager.RemoveListener(this);
        }

        public void OnMMEvent(RewardClaimEvent eventType)
        {
            Debug.Log($"WaitClaimReward OnMMEvent {eventType.reward.GetName()}");
            MMEventManager.RemoveListener(this);
            if (isBlock)
                TutorialManager.HideBlockInput();
            EndTut();
        }
    }

    #region custom action

    [System.Serializable]
    public class ShowFloatDialog : ITuTAction
    {
        public GameObjectVariable goAddress;
        public string content;
        public bool hasOffset;
        [ShowIf("hasOffset")]
        public Vector2 offset;

        public void Action(ITutorialStep tutorialStep)
        {
            var target =  goAddress == null ? TutorialManager.Instance.gameObject : goAddress.Value;
            if (hasOffset)
            {
                TutorialManager.Instance.floatPopupCtrl.ShowData(content,target.transform, offset);
            }
            else
            {
                TutorialManager.Instance.floatPopupCtrl.ShowData(content, target.transform);
            }

            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class HideFloatDialog : ITuTAction
    {
        public void Action(ITutorialStep tutorialStep)
        {
            TutorialManager.Instance.floatPopupCtrl.Hide();
            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class OpenHomeMenu : ITuTAction
    {
        public GameObjectVariable menuBtnAddress;

        public void Action(ITutorialStep tutorialStep)
        {
            menuBtnAddress.Value.GetComponent<Button>().onClick.Invoke();
            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class SetChapterPlay : ITuTAction
    {
        public IntVariable chapterVariable;
        public IntVariable stageVariable;

        public int chapter;
        public int stage;

        public void Action(ITutorialStep tutorialStep)
        {
            chapterVariable.Value = chapter;
            stageVariable.Value = stage;
            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class ShowBlackCurtain : ITuTAction
    {
        public void Action(ITutorialStep tutorialStep)
        {
            TutorialManager.Instance.ShowBlackCurtain();
            ((TutActions)tutorialStep)?.OnNextAction();   
        }

        public void StopAction(TutActions tutActions)
        {
            TutorialManager.Instance.HideBlackCurtain();
        }
    }
    
    [System.Serializable]
    public class HideBlackCurtain : ITuTAction
    {
        public void Action(ITutorialStep tutorialStep)
        {
            TutorialManager.Instance.HideBlackCurtain();
            ((TutActions)tutorialStep)?.OnNextAction();   
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class MakeHighlightElements : ITuTAction
    {
        public GameObjectVariable[] targetAddress;
        public GameObjectCollection targetCollection;
        public TweenPlayer tweenPlayer;

        public void Action(ITutorialStep tutorialStep)
        {
            if (targetAddress != null)
            {
                var targets = targetAddress.Select(x => x.Value).ToArray();
                TutorialManager.Instance.MakeHighlightElements(targets,tweenPlayer);
            }
            if (targetCollection!=null && targetCollection.Count > 0)
            {
                var targets = targetCollection.ToArray();
                TutorialManager.Instance.MakeHighlightElements(targets,tweenPlayer);
            }
            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
        
    }


    [System.Serializable]
    public class MakeHighlightElementsFind : ITuTAction
    {
        [SerializeReference] public IFindUITarget[] findUITargets;


        public void Action(ITutorialStep tutorialStep)
        {
            var targets = findUITargets.Select(x => x.Find()).ToArray();
            TutorialManager.Instance.MakeHighlightElements(targets);
            (tutorialStep as TutActions)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    [System.Serializable]
    public class ResetAllHighlightElement : ITuTAction
    {
        public void Action(ITutorialStep tutorialStep)
        {
            TutorialManager.Instance.ResetAllHighlightElement();
            ((TutActions)tutorialStep)?.OnNextAction();
        }

        public void StopAction(TutActions tutActions)
        {
        }
    }

    #endregion

    #region girl dialogue

    [Serializable]
    public class GirlDialogueShow : BaseTutStep
    {
        public string[] content;
        public string sequenceContent;
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            var i2 = string.Format(GameConst.I2_TUTORIAL, sequenceContent).ToStringI2();
            TutorialManager.dialogueCtrl.ShowData(i2.Split("|").ToArray(), OnCompleted);
        }

        private void OnCompleted()
        {
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    #endregion

    #region float dialog

    [Serializable]
    public class FloatDialogShow : BaseTutStep
    {
        public string content;
        public GameObjectVariable target;
        public bool hasOffset;
        [ShowIf("hasOffset")] public Vector2 offset;

        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            if (hasOffset)
            {
                TutorialManager.floatPopupCtrl.ShowData(content, target.Value.transform, offset);
            }
            else
            {
                TutorialManager.floatPopupCtrl.ShowData(content, target.Value.transform);
            }

            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    [Serializable]
    public class FloatDialogHide : BaseTutStep
    {
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            TutorialManager.floatPopupCtrl.Hide();
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }
    
    [Serializable]
    public class ShowPanelUnlockFeature : BaseTutStep,MMEventListener<PanelUnlockFeature.PanelUnlockFeatureCloseEvent>
    {
        public StringVariable featureId;
        public Sprite featureIcon;
        public string featureName;
        public bool notUsePanel;
        public GameObjectVariable targetAnim;
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            if (!notUsePanel)
            {
                MMEventManager.AddListener(this);
            }

            MMEventManager.TriggerEvent(new DoUnlockFeature()
            {
                idFeature = featureId,
                featureIcon = featureIcon,
                featureName = string.IsNullOrWhiteSpace(featureName)? featureName : string.Format(GameConst.I2_TUTORIAL,this.featureName).ToStringI2(),
                usePanelUnlock = !notUsePanel,
                targetFly = LogicUtils.IsScriptAddressNull(targetAnim) ? null : targetAnim.Value.transform
            });
            if (notUsePanel)
            {
                EndTut();
            }
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }

        public void OnMMEvent(PanelUnlockFeature.PanelUnlockFeatureCloseEvent eventType)
        {
            MMEventManager.RemoveListener(this);
            EndTut();
        }
    }

    #endregion

    #region save control

    [Serializable]
    public class SaveDataEnableDisable : BaseTutStep
    {
        public bool isEnable;
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            PlayerDataVariable.allowSave = isEnable;
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    [Serializable]
    public class SavePlayerData : BaseTutStep
    {
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            GameDatabase.Instance.playerDataVariable.Raise();
            EndTut();
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }

    #endregion
    
    [System.Serializable]
    public class MemoryTutPlay : BaseTutStep
    {
        public bool memory;
        public override void Play(Tutorial tutorial)
        {
            base.Play(tutorial);
            if (memory)
            {
                PlayerPrefs.SetString("tut_playing", tutorial.tutId);
            }
            else
            {
                PlayerPrefs.SetString("tut_playing", "none");
            }
            PlayerPrefs.Save();
            EndTut();
            // Timing.CallDelayed(timeWait, Segment.RealtimeUpdate, () =>
            // {
            //     TutorialManager.HideBlockInput();
            //     EndTut();
            // });
        }

        public override void Reset(Tutorial tutorial)
        {
        }

        public override void Stop()
        {
        }
    }
    
}