using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RandomFrameUIManager : MonoBehaviour
{
    [Header("Random Frame")]
    [SerializeField] private Button findRandomButton;
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private TMP_Text buttonDisplayText;
    
    [Header("Popup")]
    [SerializeField] private PopupManager notificationPopupCanvas;
    
    [Header("Main frame navigate")]
    [SerializeField] private GameObject mainFrame;
    [SerializeField] private Button backButton;
    
    [Header("Room frame navigate")]
    [SerializeField] private RoomFrameUIManager roomFrameUI;
    
    private bool _isSearching;
    private readonly string _prepareText = "Ready to play?\nFind a match!";
    private readonly string _inQueueText = "Finding Match...";
    private readonly string _prepareButtonText = "Find Match";
    private readonly string _inQueueButtonText = "Leave Queue";
    private CancellationTokenSource _cancellationTokenSource;

    void Start()
    {
        findRandomButton.onClick.AddListener(OnFindRandomMatchClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinSuccess += OnJoinHttpRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed += OnJoinRandomHttpRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed += OnListAllHttpRoomsFailed;
        }
    }

    void OnDestroy()
    {
        findRandomButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinSuccess -= OnJoinHttpRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed -= OnJoinRandomHttpRoomFailed;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed -= OnListAllHttpRoomsFailed;
        }
    }
    
    private void OnFindRandomMatchClicked()
    {
        _isSearching = !_isSearching;

        if (_isSearching)
        {
            UpdateUI(_isSearching);
            _cancellationTokenSource = new CancellationTokenSource();
            _ = FindAndJoinSuitableRoomAsync(_cancellationTokenSource.Token);
        }
        else
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
            }

            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Dispose();    
            }

            _cancellationTokenSource = null;
            UpdateUI(_isSearching);
        }
    }
    
    private async Task FindAndJoinSuitableRoomAsync(CancellationToken cancellationToken)
    {
       try
       {
            while (!cancellationToken.IsCancellationRequested)
            {
                var rooms = await HttpApiManager.Instance.HttpRoomService.ListAllRooms(cancellationToken);
                
                var suitableRoom = rooms.FirstOrDefault(room => 
                    room.Players.Count < room.MaxPlayers &&
                    room.RoomVisibility == RoomVisibility.PUBLIC &&
                    room.RoomStatus == RoomStatus.WAITING);
                
                if (suitableRoom != null)
                {
                    await HttpApiManager.Instance.HttpRoomService.JoinRoom(new HttpJoinRoomRequest(), suitableRoom.Id, cancellationToken);
                    return; 
                }
                
                await Task.Delay(2000, cancellationToken);
            }
       }
       catch (OperationCanceledException) {}
       catch (Exception ex)
       { 
           notificationPopupCanvas.ShowPopUp(ex.Message);
           _isSearching = false;
           UpdateUI(_isSearching);
       }
       finally
       {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }
       }
    }

    private void UpdateUI(bool isSearching)
    {
        if (isSearching)
        {
            displayText.text = _inQueueText;
            buttonDisplayText.text = _inQueueButtonText;
        }
        else
        {
            displayText.text = _prepareText;
            buttonDisplayText.text = _prepareButtonText;
        }
    }
    
    private void OnJoinRandomHttpRoomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }

    private void OnListAllHttpRoomsFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }
    
    private void OnBackButtonClicked()
    {
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private void OnJoinHttpRoomSuccess(HttpRoomResponse response)
    {
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
}
