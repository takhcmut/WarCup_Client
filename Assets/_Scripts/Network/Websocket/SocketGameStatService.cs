using System;
using UnityEngine;

public class SocketGameStatService : MonoBehaviour
{
    public event Action <SocketPongResponse> OnPongReceived;
    public event Action<string> OnPongFailed;

    public event Action<string> OnPingRequestFailed;

    SocketApiManager _socketApiManager;

    void Awake()
    {
        _socketApiManager = SocketApiManager.Instance;
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.PongResponse, OnPongResponseReceived);
        }
    }
    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.PongResponse, OnPongResponseReceived);
        }
    }

    public async void SendPingRequest()
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnPingRequestFailed?.Invoke("Socket not connected or not available for sending ping request.");
            return;
        }

        try
        {
            byte[] data = new byte[0];
            await _socketApiManager.SendMessage(MessageType.PingRequest, data);
        }
        catch (Exception e)
        {
            OnPingRequestFailed?.Invoke($"Send ping request error: {e.Message}");
        }
    }

    public void OnPongResponseReceived(short messageType, byte[] messageData)
    {
        try
        {
            SocketPongResponse response = SocketPongResponse.Deserialize(messageData);
            if (response == null)
            {
                OnPongFailed?.Invoke("Deserialize pong response failed");
                return;
            }
            OnPongReceived?.Invoke(response);
        }
        catch (Exception e)
        {
            OnPongFailed?.Invoke($"Receive pong response error: {e.Message}");
        }
    }
}
