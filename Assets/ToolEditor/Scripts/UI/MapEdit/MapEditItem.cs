using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Game02ToolEditor.Wave;

namespace Game02ToolEditor
{
    public class MapEditItem : MonoBehaviour
    {
        [SerializeField] private MapEditList panelUI;
        [SerializeField] private TMP_Text txtWaveId;
        [SerializeField] private TMP_Text txtFormationName;
        [SerializeField] private TMP_InputField inputGroupId;
        [SerializeField] private TMP_InputField inputHPMul;
        [SerializeField] private TMP_InputField inputDmgMul;
        [SerializeField] private TMP_InputField inputReduceDmg;

        [Header ("Buttons")]
        [SerializeField] private Button btnReward;
        [SerializeField] private Button btnEditDetail;
        [SerializeField] private Button btnDuplicate;
        [SerializeField] private Button btnDelete;

        private WaveData _wave;

        // Start is called before the first frame update
        void Start()
        {
            btnEditDetail.onClick.AddListener(OnEditClicked);
            btnDuplicate.onClick.AddListener(OnDulicateClicked);
            btnDelete.onClick.AddListener(OnDeleteClicked);

            inputGroupId.onEndEdit.AddListener(OnGroupIdEdited);
            inputHPMul.onEndEdit.AddListener(OnHPMulEdited);
            inputDmgMul.onEndEdit.AddListener(OnDmgMulEdited);
            inputReduceDmg.onEndEdit.AddListener(OnReduceDmgChanged);
        }

        public void UpdateUI(WaveData wave)
        {
            _wave = wave;
            txtWaveId.text = $"{wave.id}";
            inputGroupId.text = $"{wave.waveGroup}";
            inputHPMul.text = $"{wave.hpMul}";
            inputDmgMul.text = $"{wave.dmgMul}";
            inputReduceDmg.text = $"{wave.reduceDmgMul}";
            ReadWaveData();
        }

        void OnEditClicked()
        {
            MapManager.Instance.SetCurWaveData(_wave);
            if (_wave.isTrap)
            {
                SceneManager.LoadScene("WaveTrapScene");
                return;
            }
            SceneManager.LoadScene("WaveScene");
        }

        void OnDulicateClicked()
        {
            WaveManager.Instance.DuplicateWave(_wave);
        }

        void OnDeleteClicked()
        {
            WaveManager.Instance.DeleteWave(_wave);
        }

        void OnGroupIdEdited(string text) {
            UpdateData();
        }

        void OnHPMulEdited(string text) {
            UpdateData();
        }

        void OnDmgMulEdited(string text) {
            UpdateData();
        }

        void UpdateData()
        {
            _wave.dmgMul = float.Parse(inputDmgMul.text);
            _wave.hpMul = float.Parse(inputHPMul.text);
            _wave.reduceDmgMul = float.Parse(inputReduceDmg.text);
            _wave.waveGroup = int.Parse(inputGroupId.text);
            panelUI.UpdateWaveData(_wave);
        }

        void ReadWaveData()
        {
            if (_wave.isTrap)
            {
                txtWaveId.text += $" - Trap";
            }
            var findPath = _wave.paths.Find(p => p.isBoss);
            if(findPath != null)
            {
                txtWaveId.text += $" - Boss";
            }
            
            if(_wave.formations.Count > 0) txtFormationName.text = _wave.formations[0].formationData.name;
        }

        public WaveData GetWaveData()
        {
            return _wave;
        }

        private void OnReduceDmgChanged(string text)
        {
            UpdateData();
        }
    }
}