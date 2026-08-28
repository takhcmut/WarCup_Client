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

    void OnEnable()
    {
        findRandomButton.onClick.AddListener(OnFindRandomMatchClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed += OnJoinRandomFailed;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed += OnJoinRandomFailed;
        }
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess += OnJoinRandomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed += OnJoinRandomFailed;
        }
        
        EnableUI();
    }

    void OnDisable()
    {
        _isSearching = false;
        
        findRandomButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed -= OnJoinRandomFailed;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed -= OnJoinRandomFailed;
        }
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess -= OnJoinRandomSuccess;
            SocketApiManager.Instance.SocketAuthService.OnSocketAuthFailed -= OnJoinRandomFailed;
        }
    }
    
    private void OnFindRandomMatchClicked()
    {
        _isSearching = !_isSearching;

        if (_isSearching)
        {
            DisableBackButton();
            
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
            
            EnableUI();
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
                    DisableUI();
                    await HttpApiManager.Instance.HttpRoomService.JoinRoom(new HttpJoinRoomRequest(), suitableRoom.Id,
                        cancellationToken);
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
           
           EnableUI();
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
    
    private void OnJoinRandomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
        EnableUI();
    }
    
    private void OnBackButtonClicked()
    {
        DisableUI();
        
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private void OnJoinRandomSuccess()
    {
        DisableUI();
        
        displayText.text = _prepareText;
        buttonDisplayText.text = _prepareButtonText;
        
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private void DisableUI()
    {
        findRandomButton.interactable = false;
        backButton.interactable = false;
    }

    private void EnableUI()
    {
        findRandomButton.interactable = true;
        backButton.interactable = true;
    }

    private void DisableBackButton()
    {
        backButton.interactable = false;
    }
}
