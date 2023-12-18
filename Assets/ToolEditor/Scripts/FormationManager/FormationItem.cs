using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityGoogleDrive;

namespace Game02ToolEditor { 
    public class FormationItem : MonoBehaviour
    {

        [SerializeField] private FormationListUI panelUI;

        [SerializeField] private TMP_Text txtName;

        [SerializeField] private Image imagePreview;

        [SerializeField] private Toggle btnSetPath;

        private FormationData _formation;
        private void Start()
        {
            btnSetPath.onValueChanged.AddListener(OnSetFormation);
        }

        public void UpdateUI(FormationData formation)
        {
            _formation = formation;
            txtName.text = formation.name;
            if (!string.IsNullOrEmpty(formation.imagePath)) SetImageSpriteFromUrl(formation.imagePath);
        }

        private void OnSetFormation(bool isOn)
        {
            if (isOn)
                panelUI.SetFormation(_formation);
        }

        public FormationData GetFormationData()
        {
            return _formation;
        }

        public void SetItemActive(bool enable = true)
        {
            btnSetPath.isOn = enable;
        }

        private void SetImageSprite(string imagePath)
        {
            if (!File.Exists(imagePath)) return;
            byte[] fileData = File.ReadAllBytes(imagePath);              // 1.read the bytes array
            Texture2D tex = new Texture2D(2, 2);                 // 2.create a texture named tex
            tex.LoadImage(fileData);                             // 3.load inside tx the bytes and use the correct image size 
            Rect rec = new Rect(0, 0, tex.width, tex.height);    // 4.create a rect using the textute dimensions
            Sprite spriteToUse = Sprite.Create(tex, rec, new Vector2(0.5f, 0.5f), 100); //5. convert the texture in sprite
            imagePreview.sprite = spriteToUse;
        }


        private void SetImageSpriteFromUrl(string imagePath)
        {
            StartCoroutine(DownloadFromDrive(imagePath));
        }

        IEnumerator DownloadFromDrive(string imagePath)
        {
            var request = GoogleDriveFiles.Download(imagePath);

            yield return request.Send();
            if (request.IsError) yield break;
            var downloadContent = request.ResponseData.Content;
            Texture2D tex = new Texture2D(2, 2);                 // 2.create a texture named tex
            tex.LoadImage(downloadContent);
            Rect rec = new Rect(0, 0, tex.width, tex.height);    // 4.create a rect using the textute dimensions
            Sprite spriteToUse = Sprite.Create(tex, rec, new Vector2(0.5f, 0.5f), 100); //5. convert the texture in sprite
            imagePreview.sprite = spriteToUse;
        }
    }
}
