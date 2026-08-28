using System;
using UnityEngine;

public class SocketMinionService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    public event Action<SocketSpawningMinionResponse> OnSpawningMinionSuccess;
    public event Action<string> OnSpawningMinionFailed;

    public event Action<SocketMinionDieResponse> OnMinionDieSuccess;
    public event Action<string> OnMinionDieFailed;

    public event Action<string> OnSendSpawningMinionFailed;

    public event Action<SocketMinionCoolDownResponse> OnMinionCoolDownSuccess;

    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.SpawnMinionResponse, ReceiveSpawnMinionResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.MinionCoolDown, ReceiveMinionCoolDownResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.SpawnMinionResponse, ReceiveSpawnMinionResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.MinionCoolDown, ReceiveMinionCoolDownResponse);
        }
    }

    private void ReceiveSpawnMinionResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketSpawningMinionResponse response = SocketSpawningMinionResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Received minion spawning failed");
                OnSpawningMinionFailed?.Invoke("Received minion spawning failed");
                _socketApiManager.Disconnect();
                return;
            }

            OnSpawningMinionSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.Log("Received minion spawning failed");
            OnSpawningMinionFailed?.Invoke($"{e.Message}");
            _socketApiManager.Disconnect();
        }
    }

    public async void SendSpawningMinionRequest(SocketSpawningMinionRequest request)
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendSpawningMinionFailed?.Invoke("Socket not connected.");
            return;
        }

        try
        {
            byte[] data = SocketSpawningMinionRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.SpawnMinionRequest, data);
        }
        catch (Exception e)
        {
            OnSendSpawningMinionFailed?.Invoke($"Send spawning minion failed: {e.Message}");
        }
    }
    
    public void ReceiveMinionCoolDownResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketMinionCoolDownResponse response = SocketMinionCoolDownResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Deserialize minion cooldown failed");
                return;
            }

            // Handle the minion cooldown response as needed
            OnMinionCoolDownSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.LogError($"Receive minion cooldown error: {e.Message}");
        }
    }
}