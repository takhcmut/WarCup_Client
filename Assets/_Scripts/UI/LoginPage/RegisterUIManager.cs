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
    
    [Header("Popup")]
    [SerializeField] private PopupManager popupCanvas;
    
    void Start()
    {
        registerButton.onClick.AddListener(OnRegisterButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnRegisterSuccess += OnRegisterAccountSuccess;
            HttpApiManager.Instance.HttpAuthService.OnRegisterFailed += OnRegisterAccountFailed;      
        }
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
    }

    void OnRegisterAccountFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
    }

    private void RemoveInput()
    {
        usernameInputField.text = "";
        passwordInputField.text = "";
    }
}
