using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using com.ootii.Messages;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	[System.Serializable]
    public class SwitchBulletDependShotRate : BaseAbilitySubController<SwitchBulletDependShotRate>
    {
        public GameObject prefabBullet;
        [MinValue(1)] public int everyNShot = 3;
        private int _countShot;
        private List<UbhBaseShot> _shot=new List<UbhBaseShot>();
        [SerializeReference] public List<IModifiedShotParam> modifiedShotParams;
        private List<UnityAction> _callbackShotFinished = new();
        private Dictionary<UbhBaseShot, int> dictCountShot = new Dictionary<UbhBaseShot, int>();
        private Dictionary<UbhBaseShot, Func<GameObject>> dictOriginBullet = new Dictionary<UbhBaseShot, Func<GameObject>>();
        private Dictionary<UbhBaseShot, List<IModifiedShotParam>> dictModifiedShotParams = new();
        protected override void OnActive()
        {
            foreach (var s in _abilityShooterRuntime._shotControllers)
            {
                foreach (var s2 in s._ShotList)
                {
                    if (s2.isEnable && s2._ShotObj != null)
                    {
                        var shotObj = s2._ShotObj;
                        dictCountShot.Add(shotObj,0);
                        dictModifiedShotParams.Add(shotObj,modifiedShotParams.Select(x=> x.Clone()).ToList());
                        _shot.Add(shotObj);
                        var indexShot = _shot.Count - 1;
                        UnityAction callback = () =>
                        {
                            OnShotFinished(indexShot);
                        };
                        _callbackShotFinished.Add(callback);
                        s2._ShotObj.OnFinishedShot += callback;
                        //Debug.Log$"SwitchBulletDependShotRate OnActive Register {shotObj.GetInstanceID()}");
                    }
                }
            }

            _abilityShooterRuntime.onAbilityReady -= OnNewWaveStart;
            _abilityShooterRuntime.onAbilityReady += OnNewWaveStart;
            // MessageDispatcher.AddListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
            OnNewWaveStart();
        }

        // private void OnNewWaveStart(IMessage rmessage)
        private void OnNewWaveStart()
        {
            Debug.Log($"Bombard Restart");
            var keys = dictCountShot.Keys.ToList();
            for (int i = 0; i < keys.Count; i++)
            {
                dictCountShot[keys[i]] = 0;
                //Debug.Log$"SwitchBulletDependShotRate OnNewWaveStart Reset {keys[i].GetInstanceID()}");
            }
        }

        protected override void OnDeActive()
        {
            _abilityShooterRuntime.onAbilityReady -= OnNewWaveStart;
            // MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
            for (int i = _shot.Count - 1; i >= 0; i--)
            {
                var shot = _shot[i];
                shot.OnFinishedShot -= _callbackShotFinished[i];
                if (dictOriginBullet[shot] != null)
                {
                    shot.SupplyBullet = dictOriginBullet[shot];
                }
                //Debug.Log$"SwitchBulletDependShotRate OnDeActive Reset {shot.GetInstanceID()}");
            }
            _shot.Clear();
            _callbackShotFinished.Clear();
            dictCountShot.Clear();
            dictOriginBullet.Clear();
            dictModifiedShotParams.Clear();
        }
        private void OnShotFinished(int indexShot)
        {
            var shot = _shot[indexShot];
            dictCountShot[shot]++;
            var curShot = dictCountShot[shot];
            //Debug.Log$"SwitchBulletDependShotRate OnShotFinished {shot.GetInstanceID()} {curShot}");
            if (curShot == (everyNShot - 1))
            {
                dictOriginBullet[shot] = shot.SupplyBullet;
                shot.SupplyBullet = GetBullet;
                ApplyChangeShotParams(shot);
            }

            if (curShot >= (everyNShot))
            {
                shot.SupplyBullet = dictOriginBullet[shot];
                dictOriginBullet[shot] = null;
                UndoChangeShotParams(shot);
                dictCountShot[shot] = 0;
            }
        }

        private void ApplyChangeShotParams(UbhBaseShot shot)
        {
            foreach (var mod in dictModifiedShotParams[shot])
            {
                mod.DoModified(shot);
            }
        }

        private void UndoChangeShotParams(UbhBaseShot shot)
        {
            for (int i = dictModifiedShotParams[shot].Count - 1; i >= 0; i--)
            {
                dictModifiedShotParams[shot][i].UnDoModified(shot);
            }
        }

        private GameObject GetBullet()
        {
            return prefabBullet;
        }


        public override IAbilitySubController Clone()
        {
            var clone = (SwitchBulletDependShotRate)base.Clone();
            clone.prefabBullet = this.prefabBullet;
            clone.everyNShot = this.everyNShot;
            clone.modifiedShotParams = modifiedShotParams.Select(x => x.Clone()).ToList();
            return clone;
        }
    }
}