using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFormation : BaseShotTiming<ShotBulletCtrlFormation>
    {
        public bool isAimTarget;
        [ListDrawerSettings(ShowIndexLabels = true)]
        public List<BulletNumberToFormationConfig> formationCollection;


        private List<Vector3> lstPos = new();
        private List<Vector3> lstRotation = new();
        public bool random;
        public bool coroutineSpawn = false;

        public override void OnShotEnable(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            if (formationCollection != null)
            {
                foreach (var f in formationCollection)
                {
                    f?.Prepare();
                }
            }

            base.OnShotEnable(abilityBaseUbhShot);
        }

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);

            var randomPos = -1;
            if (lstPos.Count > 0)
            {
                if (random)
                {
                    randomPos = Random.Range(0, lstPos.Count);
                    bullet.transform.position = shot.transform.position + lstPos[randomPos];
                }
                else
                {
                    var indexPos = indexBullet;
                    if (indexPos >= lstPos.Count) indexPos = indexPos % lstPos.Count;
                    bullet.transform.position = shot.transform.position + lstPos[indexPos];
                }
            }

            if (lstRotation.Count > 0)
            {
                if (randomPos >= 0 && randomPos < lstRotation.Count)
                {
                    bullet.transform.rotation = shot.transform.rotation * Quaternion.Euler(lstRotation[randomPos]);
                }
                else
                {
                    var indexRotate = indexBullet;
                    if (indexRotate >= lstRotation.Count) indexRotate = indexRotate % lstRotation.Count;
                    bullet.transform.rotation = shot.transform.rotation * Quaternion.Euler(lstRotation[indexRotate]);
                }
            }
            else
            {
                bullet.transform.rotation = shot.transform.rotation;
            }

            if (isAimTarget && shot.findTargetShot != null)
            {
                if (shot.findTargetShot.GetCurrentTarget(out var target))
                {
                    var angle = Vector2.SignedAngle(Vector2.up, target - bullet.transform.position);
                    bullet.transform.rotation = Quaternion.Euler(0f,0f,angle);
                }
            }

            yield return null;
        }

        public override bool IsCoroutineSpawn()
        {
            return coroutineSpawn;
        }

        public override void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            base.OnStartShot(abilityBaseUbhShot);
            lstPos = formationCollection.FirstOrDefault(x => x.numberBullet.Contains(shot._BulletNum))?.LstPos;
            if (lstPos == null)
            {
                lstPos = formationCollection.First()?.LstPos;
            }

            lstRotation = formationCollection.FirstOrDefault(x => x.numberBullet.Contains(shot._BulletNum))
                ?.LstRotation;
            if (lstRotation == null)
            {
                lstRotation = formationCollection.First()?.LstRotation;
            }
        }


        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFormation)base.Clone();
            clone.formationCollection = formationCollection;
            clone.random = random;
            clone.coroutineSpawn = coroutineSpawn;
            return clone;
        }

        public override void OnStopShot()
        {
            
        }
    }

    [System.Serializable]
    public class BulletNumberToFormationConfig
    {
        public List<int> numberBullet;
        public bool usePrefab;
        [ShowIf("@usePrefab")] public GameObject prefab;
        [ShowIf("@usePrefab")] public bool usePrefabRotation;
        [ShowIf("@!usePrefab")] public List<Vector3> lstPos = new();
        [ShowIf("@!usePrefab")] public List<Vector3> lstRotation = new();

        public List<Vector3> LstPos => usePrefab ? _lstPosPrefab : lstPos;
        public List<Vector3> LstRotation => usePrefab ? _lstRotationPrefab : lstRotation;

        private List<Vector3> _lstPosPrefab;
        private List<Vector3> _lstRotationPrefab;

        public void Prepare()
        {
            if (usePrefab) LoadPrefabData();
        }

        private void LoadPrefabData()
        {
            _lstPosPrefab = new List<Vector3>();
            _lstRotationPrefab = new List<Vector3>();
            for (int i = 0; i < prefab.transform.childCount; i++)
            {
                _lstPosPrefab.Add(prefab.transform.GetChild(i).localPosition);
                if (usePrefabRotation)
                    _lstRotationPrefab.Add(prefab.transform.GetChild(i).localRotation.eulerAngles);
            }
        }
    }
}