using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.Core;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShip.UI
{
    public class IdleRewardPanel : BaseBox<RewardItemUI, RewardData>
    {
        public IdleRewardsDataVariable idleRewardsDataVariable;
        public TMP_Text idleTimeTxt;
        public GameObject[] spdGroup;
        public Button btnClaim;
        public GameObject viewReward;
        public GameObject noReward;
        public float minTimeClaim = 30f;
        public GameEvent eventQuickRewardOpen;
        public Button quickButton;
        private List<IdleRewardCalculate> _idleRewardCalculates = new();
        private TMP_Text _textBtnClaim;
        private TMP_Text TextBtnClaim
        {
            get
            {
                if (_textBtnClaim == null)
                {
                    _textBtnClaim = btnClaim.GetComponentInChildren<TMP_Text>();
                }

                return _textBtnClaim;
            }
        }
            
        private void OnEnable()
        {
            idleRewardsDataVariable.LoadData();
            Refresh();

            quickButton.onClick.AddListener(OnClickQuickButton);
        }

        private void OnClickQuickButton()
        {
            int remainAds = GameDatabase.Instance.playerDataVariable.Value.DataSaveIdleReward.remainingAds;
            int remainEnergy = GameDatabase.Instance.playerDataVariable.Value.DataSaveIdleReward.remainingEnergy;
            if(remainAds != 0 ||  remainEnergy != 0 )
            {
                eventQuickRewardOpen.Raise();
            }
            else
            {
                NotiPanel.instance.SpawnNotiI2(GameConst.NOMORE_TODAY);
            }    
        }

        private void Refresh()
        {
            StopAllCoroutines();
            _idleRewardCalculates.Clear();
            DataSource = idleRewardsDataVariable.RewardsList.Where(x => (x as IRewardQuantity).GetAmount() > 0).Select(
                x => new RewardData()
                {
                    reward = x
                }).ToList();


            int claimAmount = 0;
            for (int i = 0; i < spdGroup.Length; i++)
            {
                if (idleRewardsDataVariable.RewardsList.Count > i)
                {
                    var rewardInfo = idleRewardsDataVariable.RewardsList[i];
                    claimAmount += (rewardInfo as IRewardQuantity)?.GetAmount() ?? 0;
                    var mod = (rewardInfo.GetModifyCtrl() as IdleRewardCalculate);
                    _idleRewardCalculates.Add(mod);
                    spdGroup[i].GetComponentInChildren<TMP_Text>().text = mod.GetSpeed();
                    // spdGroup[i].SetActive(true);
                }
                else
                {
                    spdGroup[i].GetComponentInChildren<TMP_Text>().text = "0/h";
                    // spdGroup[i].SetActive(false);
                }
            }

            var idleTime = WorldTimeAPI.Now.Subtract(idleRewardsDataVariable.SaveData.lastDateTimeClaim).TotalSeconds;
            // btnClaim.interactable = idleTime >= minTimeClaim;
            // viewReward.gameObject.SetActive(idleTime >= minTimeClaim);
            // noReward.gameObject.SetActive(idleTime < minTimeClaim);

            btnClaim.interactable = claimAmount > 0;
            if (claimAmount > 0)
            {
                btnClaim.interactable = idleTime >= minTimeClaim;
                if (idleTime >= minTimeClaim)
                {
                    TextBtnClaim.text = $"UI/Claim".ToStringI2();
                }
                else
                {
                    TextBtnClaim.text = FormatSecondsToHHMMSS((int)(minTimeClaim - idleTime));
                }
            }
            viewReward.gameObject.SetActive( claimAmount > 0);
            noReward.gameObject.SetActive( claimAmount <= 0);

            // if (idleTime < minTimeClaim)
            // {
            //     StartCoroutine(DoDelayAction(minTimeClaim - idleTime, () => { Refresh(); }));
            // }

            StartCoroutine(CorouUpdateIdleTime());
            StartCoroutine(DoDelayAction(1f,()=> Refresh()));
        }

        private IEnumerator CorouUpdateAmount()
        {
            while (true)
            {
                /*float minWait = minTimeClaim;
                for (int i = 0; i < _idleRewardCalculates.Count; i++)
                {
                    var mod = _idleRewardCalculates[i];
                    var remainTime =
                        mod.GetRemainTime() - WorldTimeAPI.Instance.GetTimeNow().Subtract(mod.TimeCalculate).TotalSeconds;
                    minWait = Mathf.Max(1f, Mathf.Min(minWait, (float)remainTime));
                }
                yield return new WaitForSeconds(1f);
                if (minWait <= 0)
                {
                    yield return new WaitForEndOfFrame();
                }
                else
                {
                    yield return new WaitForSeconds(minWait);
                }
                RefreshRewards();*/
                yield return new WaitForSeconds(1f);
                Refresh();
            }
        }

        private void RefreshRewards()
        {
            DataSource = idleRewardsDataVariable.RewardsList.Where(x => (x as IRewardQuantity).GetAmount() > 0).Select(
                x => new RewardData()
                {
                    reward = x
                }).ToList();
        }


        private IEnumerator DoDelayAction(double idleTime, Action action)
        {
            yield return new WaitForSeconds((float)idleTime);
            action?.Invoke();
        }

        public void ClaimAllRewards()
        {
            var rewards = new List<IReward>();

            LogicUtils.ExtractRewards(rewards, idleRewardsDataVariable.RewardsList.Cast<IReward>().ToList());
            idleRewardsDataVariable.ClaimRewards();
            GameDatabase.Instance.popupInfoRewardsGameEvent.Raise(new PopupInfoRewards()
            {
                rewards = rewards,
                saveType = RewardClaimTiming.Immediate,
            });
            Refresh();
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            quickButton.onClick.RemoveListener(OnClickQuickButton);
        }

        private IEnumerator CorouUpdateIdleTime()
        {
            while (true)
            {
                idleTimeTxt.text = FormatSecondsToHHMMSS(Mathf.Max(0,
                    Mathf.Min(
                        (int)WorldTimeAPI.Now.Subtract(idleRewardsDataVariable.SaveData.lastDateTimeClaim).TotalSeconds,
                        idleRewardsDataVariable.Value.idleSecondsMax)));

                yield return new WaitForEndOfFrame();
            }
        }

        public static string FormatSecondsToHHMMSS(int totalSeconds)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
            return string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }
    }
}