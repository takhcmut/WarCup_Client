using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class SocketLoadMapService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;
    
    public event Action<SocketLoadMapResponse> OnLoadMapSuccess;
    public event Action<string> OnLoadMapFailed;
    public readonly TaskCompletionSource<bool> MapLoadCompletionSource = new TaskCompletionSource<bool>();
    
    public TaskCompletionSource<bool> _mapLoadTcs;

    public Task<bool> PrepareForNextMapLoad(CancellationToken ct = default)
    {
        _mapLoadTcs?.TrySetCanceled();

        _mapLoadTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        if (ct.CanBeCanceled)
        {
            ct.Register(() => _mapLoadTcs?.TrySetCanceled(ct));
        }

        return _mapLoadTcs.Task;
    }
    
    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.LoadMapResponse, ReceiveLoadMapResponse);
        }
    }
    
    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.LoadMapResponse, ReceiveLoadMapResponse);
        }
    }
    
    private async void ReceiveLoadMapResponse(short messageType, byte[] messageData)
    {
        try
        {
            SocketLoadMapResponse response = SocketLoadMapResponse.Deserialize(messageData);

            if (response == null)
            {
                Debug.Log("Load map failed");
                OnLoadMapFailed?.Invoke("Load map failed");
                _mapLoadTcs?.TrySetResult(false);
                //MapLoadCompletionSource.SetResult(false);
                _socketApiManager.Disconnect();
                return;
            }
            
            GlobalAudioManager.Instance.PlayMusic(BackgroundMusicState.InGame);
            await SceneEventManager.RequestSceneLoad($"Map {response.MapID.ToString()}");
            _mapLoadTcs?.TrySetResult(true);
            OnLoadMapSuccess?.Invoke(response);
            
            //MapLoadCompletionSource.SetResult(true);
        }
        catch (Exception e)
        {
            Debug.Log("Load map failed");
            OnLoadMapFailed?.Invoke($"{e.Message}");
            //MapLoadCompletionSource.SetResult(false);
            _mapLoadTcs?.TrySetException(e);
            _socketApiManager.Disconnect();
        }
    }
}
