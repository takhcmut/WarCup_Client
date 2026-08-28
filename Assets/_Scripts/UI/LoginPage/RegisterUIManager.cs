using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RegisterUIManager : MonoBehaviour
{
    [Header("Register Form")]
    [SerializeField] private TMP_InputField usernameInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private Button registerButton;
    [SerializeField] private Button loginButton;
    
    [Header("Popup")]
    [SerializeField] private PopupManager popupCanvas;
    
    void OnEnable()
    {
        registerButton.onClick.AddListener(OnRegisterButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnRegisterSuccess += OnRegisterAccountSuccess;
            HttpApiManager.Instance.HttpAuthService.OnRegisterFailed += OnRegisterAccountFailed;      
        }
        
        EnableUI();
        RemoveInput();
    }
    
    void OnDestroy()
    {
        registerButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnRegisterSuccess -= OnRegisterAccountSuccess;
            HttpApiManager.Instance.HttpAuthService.OnRegisterFailed -= OnRegisterAccountFailed;   
        }
    }

    void OnRegisterButtonClicked()
    {
        DisableUI();
        
        string username = usernameInputField.text;
        string password = passwordInputField.text;

        HttpAuthRequest request = new HttpAuthRequest()
        {
            Username = username,
            Password = password
        };
        
        HttpApiManager.Instance.HttpAuthService.Register(request);
        
        RemoveInput();
    }

    void OnRegisterAccountSuccess(string message)
    {
        popupCanvas.ShowPopUp(message);
        EnableUI();
    }

    void OnRegisterAccountFailed(string message)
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
