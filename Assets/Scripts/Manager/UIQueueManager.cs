using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIQueueManager : MonoBehaviour
{
    public List<IBasePopup> _uiStackList = new();
    private bool _hasUIOpening;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void AddUIToStack(IBasePopup ui, bool updateInputState)
    {
        if (_uiStackList.Count > 0)
        {
            var index = _uiStackList.FindIndex(u => u == ui);

            if (index < 0)
            {
                // Not found
                _uiStackList.Add(ui);
            }
            else
            {
                if (index == _uiStackList.Count - 1)
                {
                    return;
                }

                _uiStackList.RemoveAt(index);
                _uiStackList.Add(ui);
            }
        }
        else
        {
            _uiStackList.Add(ui);
        }

        _uiStackList.RemoveAll(item => item == null);
        _hasUIOpening = _uiStackList.Count > 0;
        if (updateInputState) UpdateGameplayInputState($"AddUIToStack {ui.GetGameObject().name}");
    }

    public void RemoveUIFromStack(IBasePopup ui, bool updateInputState)
    {
        if (_uiStackList.Count == 0) return;
        var index = _uiStackList.FindIndex(u => u == ui);
        if (index >= 0)
        {
            _uiStackList.RemoveAt(index);
        }

        _uiStackList.RemoveAll(item => item == null);
        _hasUIOpening = _uiStackList.Count > 0;
        if (updateInputState) UpdateGameplayInputState($"RemoveUIFromStack {ui.GetGameObject().name}");
    }

    private IBasePopup GetLastest()
    {
        return _uiStackList.Count == 0 ? null : _uiStackList.Last(u => u != null);
    }

    public void UpdateGameplayInputState(string from = null)
    {
        if (UIManager.Instance == null) return;
        UIManager.Instance.SetPlayerControll(!HasUIOpening());
    }

    public bool HasUIOpening()
    {
        return _hasUIOpening;
    }

    public void SetCurrentTopUI(IBasePopup newUI)
    {
        AddUIToStack(newUI, newUI.UpdateInputStateWhenShow());
    }

    public void ShowUI(IBasePopup ui)
    {
    }

    private void CloseAllStackUI()
    {
        if (_uiStackList == null || _uiStackList.Count == 0) return;
        var stacks = _uiStackList.ToList();

        for (int i = 0; i < stacks.Count; i++)
        {
            stacks[i].HideUI();
        }
    }

}

public interface IBasePopup
{
    public GameObject GetGameObject();

    public void HideUI();

    public bool UpdateInputStateWhenShow();
}