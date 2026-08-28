using UnityEngine;
using System;

public class SocketRespawnService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    public event Action<SocketEntityDieResponse> OnReceiverEntityDie;
    public event Action<string> OnReceiveEntityDieFailed;
    
    public event Action<SocketPlayerRespawnTimeResponse> OnReceivePlayerRespawnTime;
    public event Action<string> OnReceivePlayerRespawnTimeFailed;

    public event Action<SocketPlayerRespawnResponse> OnReceivePlayerRespawn;
    public event Action<string> OnReceivePlayerRespawnFailed;
    

    void Awake()
    {
        _socketApiManager = SocketApiManager.Instance;
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.DieResponse, OnReceivePlayerDieResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.RespawnTimeResponse, OnReceiveRespawnTimeResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.PlayerRespawnResponse, OnReceiveRespawnResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.DieResponse, OnReceivePlayerDieResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.RespawnTimeResponse, OnReceiveRespawnTimeResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.PlayerRespawnResponse, OnReceiveRespawnResponse);
        }
    }

    void OnReceivePlayerDieResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketEntityDieResponse response = SocketEntityDieResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceiveEntityDieFailed?.Invoke("Deserialize player die response failed");
                Debug.LogWarning("Deserialize player die response failed");
                return;
            }
            OnReceiverEntityDie?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceiveEntityDieFailed?.Invoke($"Receive player die error: {e.Message}");
        }
    }


    void OnReceiveRespawnTimeResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketPlayerRespawnTimeResponse response = SocketPlayerRespawnTimeResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceivePlayerRespawnTimeFailed?.Invoke("Deserialize player respawn time response failed");
                Debug.LogWarning("Deserialize player respawn time response failed");
                return;
            }
            OnReceivePlayerRespawnTime?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceivePlayerRespawnTimeFailed?.Invoke($"Receive player respawn time error: {e.Message}");
        }
    }

    void OnReceiveRespawnResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketPlayerRespawnResponse response = SocketPlayerRespawnResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceivePlayerRespawnFailed?.Invoke("Deserialize player respawn response failed");
                Debug.LogWarning("Deserialize player respawn response failed");
                return;
            }
            OnReceivePlayerRespawn?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceivePlayerRespawnFailed?.Invoke($"Receive player respawn error: {e.Message}");
        }
    }
}
