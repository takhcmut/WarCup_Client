using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Newtonsoft.Json;

public class JoinFrameUIManager : MonoBehaviour
{
    [Header("Join Frame")]
    [SerializeField] private TMP_InputField roomIdInputField;
    [SerializeField] private Button reloadButton;
    [SerializeField] private Button findButton;
    
    [Header("Popup")]
    [SerializeField] private PopupManager notificationPopupCanvas;
    [SerializeField] private PasswordPopupManager passwordPopup;
    
    [Header("Main frame navigate")]
    [SerializeField] private GameObject mainFrame;
    [SerializeField] private Button backButton;
    
    [Header("Room List")]
    [SerializeField] private RoomListManager roomListManager;
    
    [Header("Room frame navigate")]
    [SerializeField] private RoomFrameUIManager roomFrameUI;
    
    void OnEnable()
    {
        findButton.onClick.AddListener(OnFindButtonClicked);
        reloadButton.onClick.AddListener(OnReloadButtonClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnListAllSuccess += OnListAllRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed += OnJoinRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed += OnJoinRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess += OnGetRoomDetailsSuccess;
            HttpApiManager.Instance.HttpRoomService.OnGetDetailsFailed += OnJoinRoomFailed;
        }

        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess += OnJoinRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed += OnJoinRoomFailed;
        }
        
        EnableUI();
        RemoveInput();
    }
    
    void OnDisable()
    {
        findButton.onClick.RemoveAllListeners();
        reloadButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnListAllSuccess -= OnListAllRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed -= OnJoinRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed -= OnJoinRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess -= OnGetRoomDetailsSuccess;
            HttpApiManager.Instance.HttpRoomService.OnGetDetailsFailed -= OnJoinRoomFailed;
        }
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess -= OnJoinRoomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed -= OnJoinRoomFailed;
        }
    }
    
    private void OnBackButtonClicked()
    {
        DisableUI();
        
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
        
        RemoveInput();
    }

    private void OnJoinRoomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
        roomListManager.LoadRoomList();
        
        EnableUI();
    }

    private void OnJoinRoomSuccess()
    {
        DisableUI();
        
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    private void OnFindButtonClicked()
    {
        DisableUI();
        
        string roomId = roomIdInputField.text;
        HttpApiManager.Instance.HttpRoomService.GetRoomDetails(roomId);
        
        RemoveInput();
    }

    private void OnReloadButtonClicked()
    {
        DisableUI();
        roomListManager.LoadRoomList();
        RemoveInput();
    }

    private async void OnGetRoomDetailsSuccess(HttpRoomResponse response)
    {
        DisableUI();
        
        string dataJson = JsonConvert.SerializeObject(response.Data);
        var room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
        
        if (room.RoomVisibility == RoomVisibility.PUBLIC)
        {
            await HttpApiManager.Instance.HttpRoomService.JoinRoom(new HttpJoinRoomRequest(), room.Id, CancellationToken.None);
        }
        else
        {
            DisableUI();
            PasswordPopupManager passwordPopupManager = Instantiate(passwordPopup);
            passwordPopupManager.OnJoinButtonPressed +=  async (password) =>
            {
                HttpJoinRoomRequest httpJoinRoomRequest = new HttpJoinRoomRequest()
                {
                    Password = password,
                };
                
                await HttpApiManager.Instance.HttpRoomService.JoinRoom(httpJoinRoomRequest, room.Id, CancellationToken.None);
            };
            passwordPopupManager.OnBackPressed += EnableUI;
        }
    }

    private void OnListAllRoomSuccess()
    {
        EnableUI();
    }
    
    private void DisableUI()
    {
        reloadButton.interactable = false;
        findButton.interactable = false;
        backButton.interactable = false;
        
        roomListManager.DisableUI();
    }

    private void EnableUI()
    {
        reloadButton.interactable = true;
        findButton.interactable = true;
        backButton.interactable = true;
        
        roomListManager.EnableUI("");
    }

    private void RemoveInput()
    {
        roomIdInputField.text = "";
    }
}
