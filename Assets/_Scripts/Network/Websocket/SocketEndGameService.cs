using UnityEngine;
using System;

public class SocketEndGameService : MonoBehaviour
{
    public event Action<SocketPlayerDefeatResponse> OnPlayerDefeat;
    public event Action OnPlayerWin;
    public event Action OnPlayerLose;
    private SocketApiManager _socketApiManager;


    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        _socketApiManager.RegisterMessageHandler(MessageType.PlayerDefeat, OnPlayerDefeatResponseReceived);
        _socketApiManager.RegisterMessageHandler(MessageType.PlayerWin, OnPlayerWinReceived);
        _socketApiManager.RegisterMessageHandler(MessageType.PlayerLose, OnPlayerLoseReceived);
    }

    void OnDisable()
    {
        _socketApiManager.UnregisterMessageHandler(MessageType.PlayerDefeat, OnPlayerDefeatResponseReceived);
        _socketApiManager.UnregisterMessageHandler(MessageType.PlayerWin, OnPlayerWinReceived);
        _socketApiManager.UnregisterMessageHandler(MessageType.PlayerLose, OnPlayerLoseReceived);
    }

    public void OnPlayerDefeatResponseReceived(short messageType, byte[] messageData)
    {
        try
        {
            SocketPlayerDefeatResponse response = SocketPlayerDefeatResponse.Deserialize(messageData);
            if (response == null)
            {
                Debug.LogError("Failed to deserialize player defeat response.");
                return;
            }
            Debug.Log("Player defeat response received.");
            OnPlayerDefeat?.Invoke(response);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error processing player defeat response: {e.Message}");
        }
    }
    
    public void OnPlayerWinReceived(short messageType, byte[] messageData)
    {   
        Debug.Log("Player win response received.");
        try
        {
            OnPlayerWin?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error processing player win response: {e.Message}");
        }
    }

    public void OnPlayerLoseReceived(short messageType, byte[] messageData)
    {
        Debug.Log("An Bùi đã bị tiêu diệt");
        try
        {
            OnPlayerLose?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error processing player lose response: {e.Message}");
        }
    }

}
