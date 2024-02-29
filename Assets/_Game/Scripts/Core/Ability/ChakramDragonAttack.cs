using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace SpaceShip.Core
{
    public class ChakramDragonAttack : MonoBehaviour
    {
        public Transform targetCtrl;

        public float timePerAttack;
        public int totalAttack;
        public float radiusMin;
        public float radiusMax;
        public GameObject damageComponent;

        public void DoAttack()
        {
            StartCoroutine(IEAttack());
        }

        private IEnumerator IEAttack()
        {
            
            for (int i = 0; i < totalAttack; i++)
            {
                var range = Random.Range(radiusMin, radiusMax);
                var angle = Random.Range(0f, 360f);
                var direction = Quaternion.Euler(0f, 0f, angle) * Vector2.up * range;
                var position = targetCtrl.transform.position;
                var point1 = direction;
                var point2 = direction * -1f;
                var seq = DOTween.Sequence();
                seq.Append(targetCtrl.DOLocalMove(point1, timePerAttack / 4f))
                    .AppendInterval(timePerAttack / 4f)
                    .Append(targetCtrl.DOLocalMove(point2, timePerAttack / 2f))
                    .AppendInterval(timePerAttack / 2f)
                    .Append(targetCtrl.DOLocalMove(point2, timePerAttack / 4f));
                yield return new WaitForSeconds(timePerAttack);
            }
        }
    }
}