using System;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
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
    
    void Start()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess += OnLobbyInitializeSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeFailed += OnLobbyInitializeFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingSuccess += OnReceivePickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingFailed += OnReceivePickingFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReadySuccess += OnReadySuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReadyFailed += OnReadyFailed;

            SocketApiManager.Instance.SocketLobbyService.OnSendPickingFailed += OnSendPickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnSendReadyFailed += OnSendReadySuccess;
        }
    }

    void OnDestroy()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess -= OnLobbyInitializeSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeFailed -= OnLobbyInitializeFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingSuccess -= OnReceivePickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReceivePickingFailed -= OnReceivePickingFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnReadySuccess -= OnReadySuccess;
            SocketApiManager.Instance.SocketLobbyService.OnReadyFailed -= OnReadyFailed;
            
            SocketApiManager.Instance.SocketLobbyService.OnSendPickingFailed -= OnSendPickingSuccess;
            SocketApiManager.Instance.SocketLobbyService.OnSendReadyFailed -= OnSendReadySuccess;
        }
    }

    private void OnLobbyInitializeSuccess(SocketLobbyResponse response)
    {
        List<SocketPlayerLobbyResponse> players = response.Players;
        for (int i = 0; i < players.Count; i++)
        {
            ChampionCardManager card = Instantiate(championCards[i], gridContent);
            card.SetPlayerName(response.Players[i].Username);
            
            if (response.Players[i].Username == PlayerInformationManager.Instance.PlayerAuthInformation.Username)
            {
                card.SetMainPlayerName();
            }
        }
    }

    private void OnReceivePickingSuccess(SocketPickingResponse response)
    {
        int slot = response.Slot;
        int championId = response.ChampionID;
        
        championCards[slot].SetChampionData(championsData[championId]);
    }

    private void OnReadySuccess(SocketReadyResponse response)
    {
        int slot = response.Slot;
        championCards[slot].SetReady();
    }
    
    private void OnLobbyInitializeFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
    }

    private void OnReceivePickingFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
    }

    private void OnReadyFailed(string message)
    {
        popupCanvas.ShowPopUp(message);
    }

    private void OnSendPickingSuccess(string message)
    {
        popupCanvas.ShowPopUp(message);
    }

    private void OnSendReadySuccess(string message)
    {
        popupCanvas.ShowPopUp(message);
    }
}
