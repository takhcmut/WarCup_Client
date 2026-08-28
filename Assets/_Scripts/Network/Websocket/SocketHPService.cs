using UnityEngine;
using System;

public class SocketHPService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    // Health update
    public event Action<SocketHealthResponse> OnReceiveHealthUpdate;
    public event Action<string> OnReceiveHealthUpdateFailed;

    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.HealthUpdate, ReceiveHealthUpdate);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.HealthUpdate, ReceiveHealthUpdate);
        }
    }

    private void ReceiveHealthUpdate(short messageType, byte[] messageData)
    {
        Debug.Log("Recieved HP Update");
        try
        {
            var response = SocketHealthResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceiveHealthUpdateFailed?.Invoke("Deserialize health update failed");
                return;
            }

            OnReceiveHealthUpdate?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceiveHealthUpdateFailed?.Invoke($"Receive health update error: {e.Message}");
        }
    }
}
