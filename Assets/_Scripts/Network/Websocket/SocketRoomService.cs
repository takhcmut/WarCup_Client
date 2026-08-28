using System;
using System.Reflection;
using UnityEngine;

public class SocketRoomService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public event Action<string> OnRoomMessageReceivedSuccess;
    public event Action<string> OnRoomMessageReceivedFailed;
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }
    
    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.RoomMessageResponse, ReceiveSocketRoomResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.RoomMessageResponse, ReceiveSocketRoomResponse);
        }
    }
    
    private void ReceiveSocketRoomResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketRoomMessageResponse response = SocketRoomMessageResponse.Deserialize(messageData);

            if (response == null)
            {
                OnRoomMessageReceivedFailed?.Invoke("Get room message failed");
                return;
            }
            
            OnRoomMessageReceivedSuccess?.Invoke(response.RoomID);
        }
        catch (Exception e)
        {
            OnRoomMessageReceivedFailed?.Invoke($"{e.Message}");
        }
    }
}