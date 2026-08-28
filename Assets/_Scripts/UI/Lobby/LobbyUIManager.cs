using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LobbyUIManager : MonoBehaviour
{
    [Header("Popup")] 
    [SerializeField] private PopupManager popupCanvas;

    [Header("Player cards")]
    [SerializeField] private Transform gridContent;
    [SerializeField] private List<ChampionCardManager> championCards;
    
    [Header("Card Information")]
    [SerializeField] private List<ChampionData> championsData;
    
    [FormerlySerializedAs("championLoader")]
    [Header("Champion Loader")]
    [SerializeField] private PrefabLoader prefabLoader;
    
    [Header("Ready Button")]
    [SerializeField] private Button readyButton;
    
    [Header("Toggle Group")]
    [SerializeField] private RadioButtonManager championToggleGroup;
    
    private List<ChampionCardManager> _currentChampionCards;
    
    private GameObject _currentModel;
    private readonly Vector3 _spawnPosition = new Vector3(3f, -1.75f, 0);
    private readonly Quaternion _spawnRotation = Quaternion.Euler(0, 200, 0);
    private readonly Vector3 _spawnScale = new Vector3(2.75f, 2.75f, 2.75f);
    
    private int _currentChampionId;
    private int _playerSlot;

    private CancellationTokenSource _cts;

    void OnEnable()
    {
        readyButton.onClick.AddListener(OnReadyButtonClick);
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess += OnLobbyInitializeSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeFailed += OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingSuccess += OnReceivePickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingFailed += OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceiveReadySuccess += OnReceiveReadySuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceiveReadyFailed += OnLobbyEventFailed;

            SocketApiManager.Instance.SocketLobbyService.OnSendPickingFailed += OnLobbyEventFailed;
            SocketApiManager.Instance.SocketLobbyService.OnSendReadyFailed += OnLobbyEventFailed;

            SocketApiManager.Instance.SocketLobbyService.OnLobbyStateSuccess += OnReceiveLobbyState;
            SocketApiManager.Instance.SocketLobbyService.OnSendEntryLobbyFailed += OnLobbyEventFailed;
        }

        championToggleGroup.SetToggleEvent();
        championToggleGroup.OnSelected += OnChampionSelected;
    }
    void OnDisable()
    {
        readyButton.onClick.RemoveAllListeners();
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess -= OnLobbyInitializeSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeFailed -= OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingSuccess -= OnReceivePickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingFailed -= OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceiveReadySuccess -= OnReceiveReadySuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceiveReadyFailed -= OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnSendPickingFailed -= OnLobbyEventFailed;
            SocketApiManager.Instance.SocketLobbyService.OnSendReadyFailed -= OnLobbyEventFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnLobbyStateSuccess -= OnReceiveLobbyState;
            SocketApiManager.Instance.SocketLobbyService.OnSendEntryLobbyFailed -= OnLobbyEventFailed;
        }
        
        championToggleGroup.ClearToggleEvents();
        championToggleGroup.OnSelected -= OnChampionSelected;
    }

    private void OnLobbyInitializeSuccess(SocketLobbyResponse response)
    {
        _currentChampionCards = new List<ChampionCardManager>();
        List<SocketPlayerLobbyResponse> players = response.Players;
        for (int i = 0; i < players.Count; i++)
        {
            ChampionCardManager card = Instantiate(championCards[i], gridContent);
            _currentChampionCards.Add(card);
            card.SetPlayerName(response.Players[i].Username);
            
            if (response.Players[i].Username == 
                PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Username)
            {
                card.SetMainPlayerCard();
                _playerSlot = response.Players[i].Slot;
            }
        }
    }

    private void OnReceivePickingSuccess(SocketPickingResponse response)
    {
        if (_currentChampionCards != null)
        {
            int slot = response.Slot;
            int championId = response.ChampionID;
        
            _currentChampionCards[slot].SetChampionData(championsData[championId]);   
        }
    }

    private void OnReceiveReadySuccess(SocketReadyResponse response)
    {
        if (_currentChampionCards != null)
        {
            int slot = response.Slot;
            _currentChampionCards[slot].SetReady();   
        }
    }
    
    private void OnLobbyEventFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
        championToggleGroup.UnlockToggle();
        readyButton.interactable = true;
    }

    private void OnReadyButtonClick()
    {
        SocketApiManager.Instance.SocketLobbyService.SendReadyRequest();
        championToggleGroup.LockToggle();
        readyButton.interactable = false;
        
        //TaskcomplettionSource in LoadMapService
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        SocketApiManager.Instance.SocketLoadMapService.PrepareForNextMapLoad(_cts.Token);
    }
    
    private void OnChampionSelected(string championId)
    {
        int newChampionId = int.Parse(championId);
        
        if (_currentModel != null)
        {
            Destroy(_currentModel);
            if (newChampionId != _currentChampionId)
            {
                _currentModel = Instantiate(prefabLoader.SpawnChampion(_playerSlot, newChampionId), _spawnPosition, _spawnRotation);
            }
        }
        else
        {
            readyButton.interactable = true;
            _currentModel = Instantiate(prefabLoader.SpawnChampion(_playerSlot, newChampionId), _spawnPosition, _spawnRotation);
        }

        _currentModel.transform.localScale = _spawnScale;
        Animator animator = _currentModel.GetComponent<Animator>();
        animator.SetTrigger("Intro");
        
        SocketApiManager.Instance.SocketLobbyService.SendPickingRequest((short)newChampionId);
        _currentChampionId = newChampionId;
    }

    private void OnReceiveLobbyState(SocketLobbyStateResponse response)
    {
        foreach (var playerPickingState in response.Players)
        {
            short slot = playerPickingState.Slot;
            short championId = playerPickingState.ChampionID;
            bool isReady = playerPickingState.IsReady;

            if (championId != -1)
            {
                _currentChampionCards[slot].SetChampionData(championsData[championId]);
            }
            
            if (isReady)
            {
                _currentChampionCards[slot].SetReady();
            }
        }
    }
}
