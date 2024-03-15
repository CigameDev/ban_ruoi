using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UIElements;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class ShotBulletCtrlFromBox : BaseShotTiming<ShotBulletCtrlFromBox>
    {
        public Vector3 halfSizeBox;
        public Vector3 offsetToShot;

        public bool centerPlayer;
        public bool shotFromBound;
        public Vector3 modCenter = Vector3.one;
        [ShowIf("shotFromBound")] public float boundThickness;
        [ShowIf("shotFromBound")] public Vector2 lookAtShot;
        public bool sizeRelativeCam;

        [ShowIf("shotFromBound")] public BoxDirection dirEnable =
            BoxDirection.Top | BoxDirection.Bottom | BoxDirection.Right | BoxDirection.Left;

        public BoxDirection dirClamp;
        public float clampOffset;

        public override IEnumerator OnBulletSpawn(UbhBullet bullet, int indexBullet)
        {
            yield return base.OnBulletSpawn(bullet, indexBullet);


            bullet.transform.position = GetRandomPos();

            if (lookAtShot != Vector2.zero)
            {
                var direction = shot.transform.position - bullet.transform.position;
                direction = new Vector2(direction.x * lookAtShot.x, direction.y * lookAtShot.y);
                var rotation = new Vector3(0f, 0f, Vector2.SignedAngle(Vector2.up, direction));
                bullet.transform.rotation = Quaternion.Euler(rotation);
            }

            yield return null;
        }

        private Vector3 GetRandomPos()
        {
            var pos = (centerPlayer ? PlaneController.Instance.transform.position : shot.transform.position);
            pos = new Vector3(pos.x * modCenter.x, pos.y * modCenter.y, pos.z * modCenter.z);
            pos += offsetToShot;
            var sizeBox = halfSizeBox;

            var camSize = Camera.main.orthographicSize;
            var dimHeightHalf = camSize;
            var dimWidthHalf = Camera.main.aspect * dimHeightHalf;
            if (sizeRelativeCam)
            {
                sizeBox = new Vector3(sizeBox.x * dimWidthHalf, sizeBox.y * dimHeightHalf, sizeBox.z);
            }

            var selectPos = Vector3.zero;
            if (shotFromBound)
            {
                int countDir = 0;
                var arraySelect = new List<BoxDirection>();
                if ((dirEnable & BoxDirection.Top) != 0) arraySelect.Add(BoxDirection.Top);
                if ((dirEnable & BoxDirection.Bottom) != 0) arraySelect.Add(BoxDirection.Bottom);
                if ((dirEnable & BoxDirection.Left) != 0) arraySelect.Add(BoxDirection.Left);
                if ((dirEnable & BoxDirection.Right) != 0) arraySelect.Add(BoxDirection.Right);
                var dirSelect = arraySelect[Random.Range(0, arraySelect.Count)];

                switch (dirSelect)
                {
                    case BoxDirection.Top:
                        selectPos = new Vector2(
                            pos.x + Random.Range(-sizeBox.x, sizeBox.x),
                            pos.y + sizeBox.y +
                            Random.Range(-boundThickness / 2f, boundThickness / 2f));
                        break;
                    case BoxDirection.Bottom:
                        selectPos = new Vector2(
                            pos.x + Random.Range(-sizeBox.x, sizeBox.x),
                            pos.y - sizeBox.y +
                            Random.Range(-boundThickness / 2f, boundThickness / 2f));
                        break;
                    case BoxDirection.Left:
                        selectPos = new Vector2(
                            pos.x - sizeBox.x +
                            Random.Range(-boundThickness / 2f, boundThickness / 2f),
                            pos.y + Random.Range(-sizeBox.y, sizeBox.y));
                        break;
                    case BoxDirection.Right:
                        selectPos = new Vector2(
                            pos.x + sizeBox.x +
                            Random.Range(-boundThickness / 2f, boundThickness / 2f),
                            pos.y + Random.Range(-sizeBox.y, sizeBox.y));
                        break;
                    default:
                        selectPos = Vector3.zero;
                        break;
                }
            }
            else
            {
                selectPos = pos + new Vector3(
                    Random.Range(-sizeBox.x, sizeBox.x),
                    Random.Range(-sizeBox.y, sizeBox.y),
                    Random.Range(-sizeBox.z, sizeBox.z)
                );
            }

            if ((dirClamp & BoxDirection.Top) != 0)
                selectPos = selectPos.MMSetY(Mathf.Min(selectPos.y, dimHeightHalf - clampOffset));
            if ((dirClamp & BoxDirection.Bottom) != 0)
                selectPos = selectPos.MMSetY(Mathf.Max(selectPos.y, -dimHeightHalf + clampOffset));
            if ((dirClamp & BoxDirection.Left) != 0)
                selectPos = selectPos.MMSetX(Mathf.Max(selectPos.x, -dimWidthHalf + clampOffset));
            if ((dirClamp & BoxDirection.Right) != 0)
                selectPos = selectPos.MMSetX(Mathf.Min(selectPos.x, dimWidthHalf - clampOffset));

            return selectPos;
        }

        public override IShotBulletCtrl Clone()
        {
            var clone = (ShotBulletCtrlFromBox)base.Clone();
            clone.halfSizeBox = halfSizeBox;
            clone.offsetToShot = offsetToShot;
            clone.shotFromBound = shotFromBound;
            clone.boundThickness = boundThickness;
            clone.lookAtShot = lookAtShot;
            clone.modCenter = modCenter;
            clone.sizeRelativeCam = sizeRelativeCam;
            clone.dirEnable = dirEnable;
            clone.dirClamp = dirClamp;
            clone.clampOffset = clampOffset;
            return clone;
        }

        public override void OnStopShot()
        {
            
        }
    }

    [System.Flags]
    public enum BoxDirection
    {
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8
    }
}