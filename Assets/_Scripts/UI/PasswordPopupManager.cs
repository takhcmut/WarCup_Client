using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PasswordPopupManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private Button joinButton;
    [SerializeField] private Button backButton;
    
    public event Action<string> OnJoinButtonPressed;
    
    void OnEnable()
    {
        joinButton.onClick.AddListener(JoinButtonClick);
        backButton.onClick.AddListener(HidePopUp);
    }

    void OnDisable()
    {
        joinButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
    }

    private void JoinButtonClick()
    {
        OnJoinButtonPressed?.Invoke(passwordInputField.text);
    }
    
    public void HidePopUp()
    {
        gameObject.SetActive(false);
    }
}
