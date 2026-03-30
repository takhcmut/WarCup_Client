using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class SocketAuthService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public event Action OnSocketAuthSuccess;
    public event Action<string> OnSocketAuthFailed;
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.OnSocketError += HandleSocketError;
            _socketApiManager.RegisterMessageHandler(MessageType.AuthResponse, ReceiveSocketAuthResponse);
        }
    }
    
    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.OnSocketError -= HandleSocketError;
            _socketApiManager.UnregisterMessageHandler(MessageType.AuthResponse, ReceiveSocketAuthResponse);
        }
    }

    public async Task ConnectAndSendSocketAuthRequest(string token, string roomID)
    {
        if (_socketApiManager == null)
        {
            OnSocketAuthFailed?.Invoke("Socket API Manager not ready.");
            return;
        }
        
        if (_socketApiManager.IsConnected)
        {
            SendAuthTokenRequest(token, roomID);
            return;
        }

        await SocketApiManager.Instance.Connect();
        SendAuthTokenRequest(token, roomID);
    }
    
    private async void SendAuthTokenRequest(string token, string roomID)
    { 
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSocketAuthFailed?.Invoke("Socket not connected for authentication or not available.");
            return;
        }

        try
        {
            SocketAuthRequest request = new SocketAuthRequest
            {
                Token = token, 
                RoomID = roomID
            };

            byte[] data = SocketAuthRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.AuthRequest, data);
        }
        catch (Exception e)
        {
            OnSocketAuthFailed?.Invoke($"{e.Message}");
        }
    }
    
    private void ReceiveSocketAuthResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketAuthResponse response = SocketAuthResponse.Deserialize(messageData);

            if (response == null)
            {
                OnSocketAuthFailed?.Invoke("Invalid authentication response format.");
                _socketApiManager.Disconnect();
                return;
            }
            
            if (response.StatusCode == 8386)
            {
                OnSocketAuthSuccess?.Invoke();
            }
            else if (response.StatusCode == 6838)
            {
                OnSocketAuthFailed?.Invoke(response.Message);
                _socketApiManager.Disconnect();
            }
            else
            {
                OnSocketAuthFailed?.Invoke($"Response format is incorrect");
                _socketApiManager.Disconnect();
            }
        }
        catch (Exception e)
        {
            OnSocketAuthFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }
    
    private void HandleSocketError(string errorMessage)
    {
        OnSocketAuthFailed?.Invoke($"Socket connection error: {errorMessage}");
    }
}