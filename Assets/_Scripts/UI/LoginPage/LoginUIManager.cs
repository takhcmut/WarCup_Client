using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LoginUIManager : MonoBehaviour
{
    [Header("Login Form")]
    [SerializeField] private TMP_InputField usernameInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    
    [Header("Popup")]
    [SerializeField] private PopupManager popupCanvas;


    void OnEnable()
    {
        loginButton.onClick.AddListener(OnLoginButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnLoginFailed += OnLoginAccountFailed;
        }
        
        EnableUI();
        RemoveInput();
    }
    
    void OnDestroy()
    {
        loginButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnLoginFailed -= OnLoginAccountFailed;
        }
    }
    
    void OnLoginButtonClicked()
    {
        DisableUI();
        
        string username = usernameInputField.text;
        string password = passwordInputField.text;

        HttpAuthRequest request = new HttpAuthRequest()
        {
            Username = username,
            Password = password
        };

        HttpApiManager.Instance.HttpAuthService.Login(request);
        RemoveInput();
    }

    void OnLoginAccountFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
        EnableUI();
    }

    private void RemoveInput()
    {
        passwordInputField.text = "";
    }

    private void DisableUI()
    {
        loginButton.interactable = false;
        registerButton.interactable = false;
    }

    private void EnableUI()
    {
        loginButton.interactable = true;
        registerButton.interactable = true;
    }
}
