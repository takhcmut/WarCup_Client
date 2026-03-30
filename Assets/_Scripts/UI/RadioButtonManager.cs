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
    
    void Start()
    {
        _toggleGroup = GetComponent<ToggleGroup>();
        
        foreach (var toggle in _toggleGroup.GetComponentsInChildren<Toggle>())
        {
            toggle.onValueChanged.AddListener((isOn) => {
                if (isOn)
                {
                    OnSelected?.Invoke(toggle.GetComponentInChildren<TMP_Text>().text);
                }
            });
        }
    }
    
    public string GetValue()
    {
        return _toggleGroup.ActiveToggles().FirstOrDefault()?.GetComponentInChildren<TMP_Text>().text;
    }
}
