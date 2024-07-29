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
        [ShowIf("@isWorld")]
        public bool follow;
        [ShowIf("@isWorld")]
        public float delayFollow ;

        [ShowIf("@isWorld")] public float speedFollow;
        [ShowIf("@isWorld")] public float rotateFollow;
        [ShowIf("@isWorld")] public float accelSpeed;

        public bool cachePosition;
        private Coroutine[] _lstIeFollow ;

        private Dictionary<int, int> cachedBullets = new();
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
                    if (cachePosition)
                    {
                        int instanceID = bullet.GetInstanceID();
                        if (!cachedBullets.ContainsKey(instanceID))
                        {
                            cachedBullets.Add(instanceID, indexBullet);
                        }
                        indexPos = cachedBullets[instanceID];
                    }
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

            if (isWorld && follow)
            {
                _lstIeFollow[indexBullet] =
                    shot.StartCoroutine(MoveBulletFollow(bullet, indexBullet,
                        randomPos >= 0 ? randomPos : indexBullet));
                bullet.bulletStartMove += () =>
                {
                    shot.StopCoroutine(_lstIeFollow[indexBullet]);
                };
            }

            yield return null;
        }
        
        

        private IEnumerator MoveBulletFollow(UbhBullet bullet, int indexBullet, int indexPos)
        {
            Vector3 offsetToShot = lstPos[indexPos];
            float waitToFollow = 0;
            var wait = new WaitForFixedUpdate();
            bool move = false;
            Vector3 targetPos = Vector3.zero;
            float speedMove = 0f;
            float timeLostSpd = 1f;
            float trackTimeStay = 0f;
            while (true)
            {
                targetPos = shot.transform.position + offsetToShot;
                
                
                /*if (!move && Vector2.Distance(bullet.transform.position, targetPos) > 0.05f)
                {
                    waitToFollow += Time.fixedDeltaTime;
                    if (waitToFollow >= delayFollow)
                    {
                        move = true;
                    }
                }

                if (move)
                {
                    speedMove = Mathf.Min(speedFollow, speedMove + accelSpeed + Time.deltaTime);
                    Vector3 direction = (targetPos - bullet.transform.position).normalized;
                    bullet.transform.position += direction * speedFollow * Time.deltaTime;
                
                    bullet.transform.Rotate(0, 0, rotateFollow * Time.deltaTime);
                    if (Vector2.Distance(bullet.transform.position, targetPos) <= 0.05f)
                    {
                        move = false;
                        waitToFollow = 0f;
                    }
                }*/
               
                
                if (!move && Vector2.Distance(bullet.transform.position, targetPos) > 0.05f)
                {
                    waitToFollow += Time.fixedDeltaTime;
                    if (waitToFollow >= delayFollow)
                    {
                        move = true;
                        trackTimeStay = 0f;
                    }
                }

                if (move)
                {
                    if (Vector2.Distance(bullet.transform.position, targetPos) > 0.1f)
                    {
                        trackTimeStay = 0f;
                    }
                    speedMove = Mathf.Min(speedFollow, speedMove + accelSpeed * Time.fixedDeltaTime);
                    bullet.transform.position = Vector2.MoveTowards(bullet.transform.position,
                        targetPos, speedMove * Time.fixedDeltaTime);
                    if (bullet.transform.position == targetPos)
                    {
                        trackTimeStay += Time.fixedDeltaTime;
                        if (trackTimeStay >= timeLostSpd)
                        {
                            move = false;
                            waitToFollow = 0f;
                            speedMove = 0;
                        }
                    }
                }
                

                yield return wait;
            }
        }
        public override bool IsCoroutineSpawn()
        {
            return coroutineSpawn;
        }

        public override void OnStartShot(AbilityBaseUbhShot abilityBaseUbhShot)
        {
            base.OnStartShot(abilityBaseUbhShot);
            if (_lstIeFollow != null)
            {
                for (int i = 0; i < _lstIeFollow.Length; i++)
                {
                    if(_lstIeFollow[i]!=null)
                     shot.StopCoroutine(_lstIeFollow[i]);
                }
            }
            _lstIeFollow = new Coroutine[shot._BulletNum];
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
            clone.follow = follow;
            clone.delayFollow = delayFollow;
            clone.speedFollow = speedFollow;
            clone.rotateFollow = rotateFollow;
            clone.accelSpeed = accelSpeed;
            clone.lstPos = lstPos;
            return clone;
        }

        public override void OnStopShot()
        {
            
        }

        public void UpdateLstPos(List<Vector3> newList)
        {
            var first = formationCollection.First();
            if (first != null)
            {
                first.lstPos = newList;
            }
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