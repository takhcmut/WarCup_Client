using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

public class CreateFrameUIManager : MonoBehaviour
{
    [Header("Create Form")]
    [SerializeField] private TMP_InputField roomNameInputField;
    [SerializeField] private ToggleGroup amountOption;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private Button confirmCreateRoomButton;
    
    [Header("Visibility")]
    [SerializeField] private Image visibilityImage;
    
    [Header("Popup")]
    [SerializeField] private PopupManager notificationPopupCanvas;
    
    [Header("Main frame navigate")]
    [SerializeField] private GameObject mainFrame;
    [SerializeField] private Button backButton;
    
    [Header("Room frame navigate")]
    [SerializeField] private RoomFrameUIManager roomFrameUI;
    
    void Start()
    {
        confirmCreateRoomButton.onClick.AddListener(OnConfirmCreateRoomClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess += OnCreateRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed += OnSocketAuthFailed;
            HttpApiManager.Instance.HttpRoomService.OnCreateFailed += OnCreateHttpRoomFailed;   
        }
    }
    
    void OnDestroy()
    {
        confirmCreateRoomButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess -= OnCreateRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed -= OnSocketAuthFailed;
            HttpApiManager.Instance.HttpRoomService.OnCreateFailed -= OnCreateHttpRoomFailed;   
        }
    }
    
    private void OnConfirmCreateRoomClicked()
    {
        string roomName = roomNameInputField.text;
        string amount = amountOption.GetComponent<RadioButtonManager>().GetValue();
        string password = passwordInputField.text;
        bool isVisible = visibilityImage.gameObject.GetComponent<RoomVisibilityManager>().IsVisible;

        HttpCreateRoomRequest httpCreateRoomRequest = new HttpCreateRoomRequest()
        {
            RoomName = roomName,
            MaxPlayers = int.Parse(amount)
        };

        if (password.Length > 0)
        {
            httpCreateRoomRequest.Password = password;
        }
        
        if (!isVisible)
        {
            httpCreateRoomRequest.RoomVisibility =  RoomVisibility.HIDDEN;
        }

        HttpApiManager.Instance.HttpRoomService.CreateRoom(httpCreateRoomRequest);
        RemoveInput();
    }
    
    private void OnCreateHttpRoomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }

    private void OnSocketAuthFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }
    
    private void RemoveInput()
    {
        roomNameInputField.text = "";
        amountOption.GetComponent<RadioButtonManager>().DefaultToggle.isOn = true;
        passwordInputField.text = "";
    }

    private void OnBackButtonClicked()
    {
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
    }

    private void OnCreateRoomSuccess()
    {
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
