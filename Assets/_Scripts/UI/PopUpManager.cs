using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    [SerializeField] private TMP_Text alertText;
    [SerializeField] private Button okButton;
    
    void OnEnable()
    {
        okButton.onClick.AddListener(HidePopUp);
    }

    void OnDisable()
    {
        okButton.onClick.RemoveAllListeners();
    }

    public void ShowPopUp(string message)
    {
        gameObject.SetActive(true);
        alertText.text = message;
    }
    
    private void HidePopUp()
    {
        gameObject.SetActive(false);
    }
}
