using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RadioButtonManager : MonoBehaviour
{
    [SerializeField] private Toggle defaultToggle;
    private ToggleGroup _toggleGroup;
    public event Action<string> OnSelected;
    
    public Toggle DefaultToggle => defaultToggle;
    
    void OnEnable()
    {
        _toggleGroup = GetComponent<ToggleGroup>();
    }
    
    public string GetValue()
    {
        return _toggleGroup.ActiveToggles().FirstOrDefault()?.GetComponentInChildren<TMP_Text>().text;
    }

    public void SetToggleEvent()
    {
        ClearToggleEvents();
        
        foreach (var toggle in _toggleGroup.GetComponentsInChildren<Toggle>())
        {
            toggle.isOn = false;
            toggle.onValueChanged.AddListener((isOn) => {
                if (isOn)
                {
                    OnSelected?.Invoke(toggle.GetComponentInChildren<TMP_Text>().text);
                    UnlockToggle();
                    toggle.interactable = false;
                }
            });
        }
    }
    
    public void ClearToggleEvents()
    {
        foreach (var toggle in _toggleGroup.GetComponentsInChildren<Toggle>())
        {
            toggle.onValueChanged.RemoveAllListeners();
        }
    }

    public void LockToggle()
    {
        foreach (var toggle in _toggleGroup.GetComponentsInChildren<Toggle>())
        {
            toggle.interactable = false;
        }
    }
    
    public void UnlockToggle()
    {
        foreach (var toggle in _toggleGroup.GetComponentsInChildren<Toggle>())
        {
            toggle.interactable = true;
        }
    }
}
