using System;
using UnityEngine;

public class SocketSyncAttributeService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    // --- Event cho SyncAttribute ---
    public event Action<SocketSyncAttributeResponse> OnSyncAttributeReceived;
    public event Action<string> OnSyncAttributeFailed;

    private void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    private void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.SyncAttributeResponse, ReceiveSyncAttributeResponse);
        }
    }

    private void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.SyncAttributeResponse, ReceiveSyncAttributeResponse);
        }
    }

    private async void ReceiveSyncAttributeResponse(short messageType, byte[] messageData)
    {
        await SocketApiManager.Instance.SocketLoadMapService.MapLoadCompletionSource.Task;
        
        try
        {
            SocketSyncAttributeResponse response = SocketSyncAttributeResponse.Deserialize(messageData);
            if (response == null)
            {
                Debug.Log("Sync attribute failed");
                OnSyncAttributeFailed?.Invoke("SyncAttribute response is null.");
                _socketApiManager.Disconnect();
                return;
            }
            
            OnSyncAttributeReceived?.Invoke(response);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SocketSyncAttributeService] Attribute exception: {ex.Message}");
            OnSyncAttributeFailed?.Invoke(ex.Message);
            _socketApiManager.Disconnect();
        }
    }
}