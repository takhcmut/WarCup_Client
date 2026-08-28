using System;
using UnityEngine;

public class SocketPositionService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    // Event receive position from server
    public event Action<SocketPositionResponse> OnReceivePositionSuccess; // this event will return an object of socketPlayerPosition
    public event Action<string> OnReceivePositionFailed;

    // Event when cannot send player position
    public event Action<string> OnSendPlayerPositionFailed;

    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.PositionResponse, ReceivePositionResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.PositionResponse, ReceivePositionResponse);
        }
    }

    private void ReceivePositionResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketPositionResponse response = SocketPositionResponse.Deserialize(messageData);

            if (response == null)
            {
                OnReceivePositionFailed?.Invoke("Deserialize position failed");
                Debug.LogError("Deserialize position failed");
                return;
            }

            OnReceivePositionSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.LogError("Receive position error");
            OnReceivePositionFailed?.Invoke($"Receive position error: {e.Message}");
        }
    }

    public async void SendPositionRequest(SocketPositionRequest request)
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendPlayerPositionFailed?.Invoke("Socket not connected.");
            return;
        }

        try
        {
            byte[] data = SocketPositionRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.PositionRequest, data);
        }
        catch (Exception e)
        {
            OnSendPlayerPositionFailed?.Invoke($"Send position failed: {e.Message}");
        }
    }

    public async void SendMinionPositionRequest(SocketMinionPositionRequest request)
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            return;
        }

        try
        {
            byte[] data = SocketMinionPositionRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.MinionPositionRequest, data);
        }
        catch (Exception e)
        {
            Debug.LogError($"Send minion position failed: {e.Message}");      
        }
    }
    
}
