using System;
using UnityEngine;

public class SocketTestService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }
    
    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.SyncTestResponse, ReceiveSyncTestResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.SyncTestResponse, ReceiveSyncTestResponse);
        }
    }

    public async void SendSyncTestRequest()
    { 
        SocketSyncTestRequest request = new SocketSyncTestRequest
        {
            GameID = "Testgame123",
        };

        byte[] data = SocketSyncTestRequest.Serialize(request);
        await _socketApiManager.SendMessage(MessageType.SyncTestRequest, data);
    }
    
    private void ReceiveSyncTestResponse(short messageType, byte[] messageData)
    {
        SocketSyncTestResponse response = SocketSyncTestResponse.Deserialize(messageData);
        SceneEventManager.RequestSceneLoad("Map 2");
    }
}