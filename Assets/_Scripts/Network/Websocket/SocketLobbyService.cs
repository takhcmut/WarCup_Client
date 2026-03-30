using System;
using UnityEngine;

public class SocketLobbyService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public Action<SocketLobbyResponse> OnLobbyInitializeSuccess;
    public Action<string> OnLobbyInitializeFailed;
    
    public Action<SocketPickingResponse> OnReceivePickingSuccess;
    public Action<string> OnReceivePickingFailed;
    
    public Action<SocketReadyResponse> OnReadySuccess;
    public Action<string> OnReadyFailed;

    public Action<string> OnSendPickingFailed;
    public Action<string> OnSendReadyFailed;
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }
    
    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.LobbyMessageResponse, ReceiveLobbyMessageResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.PickResponse, ReceiveSocketPickResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.ReadyResponse, ReceiveSocketReadyResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.LobbyMessageResponse, ReceiveLobbyMessageResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.PickResponse, ReceiveSocketPickResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.ReadyResponse, ReceiveSocketReadyResponse);
        }
    }
    
    private void ReceiveLobbyMessageResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketLobbyResponse response = SocketLobbyResponse.Deserialize(messageData);

            if (response == null)
            {
                OnLobbyInitializeFailed?.Invoke("Initialize lobby failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnLobbyInitializeSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            OnLobbyInitializeFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }

    private void ReceiveSocketPickResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketPickingResponse response = SocketPickingResponse.Deserialize(messageData);

            if (response == null)
            {
                OnReceivePickingFailed?.Invoke("Get picking response failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnReceivePickingSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            OnLobbyInitializeFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }

    private void ReceiveSocketReadyResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketReadyResponse response = SocketReadyResponse.Deserialize(messageData);

            if (response == null)
            {
                OnReadyFailed?.Invoke("Get ready response failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnReadySuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            OnLobbyInitializeFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }
    
    public async void SendPickingRequest(short championID)
    { 
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendPickingFailed?.Invoke("Socket not connected for authentication or not available.");
            return;
        }

        try
        {
            SocketPickingRequest request = new SocketPickingRequest
            {
                ChampionID = championID
            };

            byte[] data = SocketPickingRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.PickRequest, data);
        }
        catch (Exception e)
        {
            OnSendPickingFailed?.Invoke($"{e.Message}");
        }
    }
    
    public async void SendReadyRequest()
    { 
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendReadyFailed?.Invoke("Socket not connected for authentication or not available.");
            return;
        }

        try
        {
            await _socketApiManager.SendMessage(MessageType.ReadyRequest, null);
        }
        catch (Exception e)
        {
            OnSendReadyFailed?.Invoke($"{e.Message}");
        }
    }
}