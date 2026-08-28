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
    public event Action OnBackPressed;
    
    void OnEnable()
    {
        EnableUI();
        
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
        DisableUI();
        
        Destroy(gameObject);
    }
    
    private void HidePopUp()
    {
        DisableUI();
        OnBackPressed?.Invoke();
        Destroy(gameObject);
    }
    
    private void DisableUI()
    {
        joinButton.interactable = false;
        backButton.interactable = false;
    }

    private void EnableUI()
    {
        joinButton.interactable = true;
        backButton.interactable = true;
    }
}
