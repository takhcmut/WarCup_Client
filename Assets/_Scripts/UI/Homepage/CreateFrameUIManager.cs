using System;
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
    
    [Header("Popup")]
    [SerializeField] private PopupManager notificationPopupCanvas;
    
    [Header("Main frame navigate")]
    [SerializeField] private GameObject mainFrame;
    [SerializeField] private Button backButton;
    
    [Header("Room frame navigate")]
    [SerializeField] private RoomFrameUIManager roomFrameUI;

    void OnEnable()
    {
        confirmCreateRoomButton.onClick.AddListener(OnConfirmCreateRoomClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnCreateFailed += OnCreateRoomFailed;   
        }

        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess += OnCreateRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed += OnCreateRoomFailed;
        }
        
        EnableUI();
        RemoveInput();
    }
    
    void OnDisable()
    {
        confirmCreateRoomButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnCreateFailed -= OnCreateRoomFailed;   
        }

        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess -= OnCreateRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed -= OnCreateRoomFailed;   
        }
    }

    private void OnConfirmCreateRoomClicked()
    {
        DisableUI();
        
        string roomName = roomNameInputField.text;
        string amount = amountOption.GetComponent<RadioButtonManager>().GetValue();
        string password = passwordInputField.text;

        HttpCreateRoomRequest httpCreateRoomRequest = new HttpCreateRoomRequest()
        {
            RoomName = roomName,
            MaxPlayers = int.Parse(amount)
        };

        if (password.Length > 0)
        {
            httpCreateRoomRequest.Password = password;
        }

        HttpApiManager.Instance.HttpRoomService.CreateRoom(httpCreateRoomRequest);
        RemoveInput();
    }
    
    private void OnCreateRoomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
        
        EnableUI();
    }
    
    private void RemoveInput()
    {
        roomNameInputField.text = "";
        amountOption.GetComponent<RadioButtonManager>().DefaultToggle.isOn = true;
        passwordInputField.text = "";
    }

    private void OnBackButtonClicked()
    {
        DisableUI();
        
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
    }

    private void OnCreateRoomSuccess()
    {
        DisableUI();
        
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private void DisableUI()
    {
        confirmCreateRoomButton.interactable = false;
        backButton.interactable = false;
    }

    private void EnableUI()
    {
        confirmCreateRoomButton.interactable = true;
        backButton.interactable = true;
    }
}
