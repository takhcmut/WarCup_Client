using UnityEngine;
using System;

public class SocketIncomeService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public event Action<SocketInPlayGroundResponse> OnInPlayGroundSuccess;
    public event Action<SocketGoldResponse> OnReceiveGoldSuccess;
    public event Action<SocketSpawningResourceResponse> OnSpawningResourceSuccess; 
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.InPlayGroundResponse, ReceivePlayGroundResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.PlayerGoldResponse, ReceivePlayerGoldResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.SpawnResourceResponse, ReceiveSpawnResourceResponse);
        }
    }
    
    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.InPlayGroundResponse, ReceivePlayGroundResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.PlayerGoldResponse, ReceivePlayerGoldResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.SpawnResourceResponse, ReceiveSpawnResourceResponse);

        }
    }

    private void ReceivePlayGroundResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketInPlayGroundResponse response = SocketInPlayGroundResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Socket play ground failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnInPlayGroundSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log($"Socket play ground failed. Details: {e.Message}");
            _socketApiManager.Disconnect();
        }
    }

    private void ReceivePlayerGoldResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketGoldResponse response = SocketGoldResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Socket receive gold failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnReceiveGoldSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log($"Socket receive gold failed. Details: {e.Message}");
            _socketApiManager.Disconnect();
        }
    }
    
    private void ReceiveSpawnResourceResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketSpawningResourceResponse response = SocketSpawningResourceResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Socket spawn resource failed");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnSpawningResourceSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log($"Socket receive gold failed. Details: {e.Message}");
            _socketApiManager.Disconnect();
        }
    }
}