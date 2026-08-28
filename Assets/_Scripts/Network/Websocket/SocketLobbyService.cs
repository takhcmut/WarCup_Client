using System;
using UnityEngine;

public class SocketLobbyService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public event Action<SocketLobbyResponse> OnLobbyInitializeSuccess;
    public event Action<string> OnLobbyInitializeFailed;
    public event Action<SocketLobbyStateResponse> OnLobbyStateSuccess;
    
    public event Action<SocketPickingResponse> OnReceivePickingSuccess;
    public event Action<string> OnReceivePickingFailed;
    public event Action<SocketReadyResponse> OnReceiveReadySuccess;
    
    public event Action<string> OnReceiveReadyFailed;
    public event Action<string> OnSendPickingFailed;
    public event Action<string> OnSendReadyFailed;
    public event Action<string> OnSendEntryLobbyFailed; 
    
    public event Action OnStartLoadingLobby;
    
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
            _socketApiManager.RegisterMessageHandler(MessageType.LobbyEntryResponse, ReceiveLobbyEntryResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.LobbyMessageResponse, ReceiveLobbyMessageResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.PickResponse, ReceiveSocketPickResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.ReadyResponse, ReceiveSocketReadyResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.LobbyEntryResponse, ReceiveLobbyEntryResponse);
        }
    }
    
    private async void ReceiveLobbyMessageResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketLobbyResponse response = SocketLobbyResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Received lobby failed");
                OnLobbyInitializeFailed?.Invoke("Initialize lobby failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            GlobalAudioManager.Instance.PlayMusic(BackgroundMusicState.Picking);
            OnStartLoadingLobby?.Invoke();
            await SceneEventManager.RequestSceneLoad("Lobby");  
            OnLobbyInitializeSuccess?.Invoke(response);
            SendEntryLobbyRequest();
        }
        catch (Exception e)
        {
            Debug.Log("Received lobby failed");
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
                Debug.Log("Received picking failed");
                OnReceivePickingFailed?.Invoke("Get picking response failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnReceivePickingSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log("Received picking failed");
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
                Debug.Log("Received ready failed");
                OnReceiveReadyFailed?.Invoke("Get ready response failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnReceiveReadySuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log("Received ready failed");
            OnLobbyInitializeFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }

    private void ReceiveLobbyEntryResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketLobbyStateResponse response = SocketLobbyStateResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Received lobby state failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnLobbyStateSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log($"Received lobby state failed. Details: {e.Message}");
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
            await _socketApiManager.SendMessage(MessageType.ReadyRequest, Array.Empty<byte>());
        }
        catch (Exception e)
        {
            OnSendReadyFailed?.Invoke($"{e.Message}");
        }
    }

    private async void SendEntryLobbyRequest()
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendEntryLobbyFailed?.Invoke("Socket not connected for authentication or not available.");
            return;
        }

        try
        {
            await _socketApiManager.SendMessage(MessageType.LobbyEntryRequest, Array.Empty<byte>());
        }
        catch (Exception e)
        {
            OnSendEntryLobbyFailed?.Invoke($"{e.Message}");
        }
    }
}