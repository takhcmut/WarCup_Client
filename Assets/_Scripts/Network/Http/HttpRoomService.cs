using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Newtonsoft.Json;

public class HttpRoomService : MonoBehaviour
{
    [SerializeField] private StaticURL createAndListAllEndpointSuffix;
    [SerializeField] private DynamicURL getDetailsEndpointSuffix;
    [SerializeField] private DynamicURL joinEndpointSuffix;
    [SerializeField] private DynamicURL leaveEndpointSuffix;
    [SerializeField] private DynamicURL startEndpointSuffix;
    [SerializeField] private DynamicURL changeHostEndpointSuffix;
    
    private HttpApiManager _httpApiManager;

    public event Action<HttpRoomResponse> OnCreateSuccess;
    public event Action<string> OnCreateFailed;
    public event Action<string> OnListAllFailed;
    
    public event Action<HttpRoomResponse> OnGetDetailsSuccess;
    public event Action<string> OnGetDetailsFailed;
    
    public event Action<HttpRoomResponse> OnJoinSuccess; 
    public event Action<string> OnJoinFailed;
    
    public event Action OnLeaveSuccess;
    public event Action<string> OnLeaveFailed;
    
    public event Action<string> OnStartFailed;
    
    void Awake()
    {
        _httpApiManager = GetComponent<HttpApiManager>();
    }
    
    public async void CreateRoom(HttpCreateRoomRequest request)
    {
        await _httpApiManager.SendHttpRequest<HttpCreateRoomRequest, HttpRoomResponse>(
            createAndListAllEndpointSuffix.URL,
            "POST",
            async (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                HttpRoomResponse room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
                
                await SocketApiManager.Instance.SocketAuthService.ConnectAndSendSocketAuthRequest(
                    PlayerInformationManager.Instance.PlayerAuthInformation.Token,
                    room.Id);
                
                OnCreateSuccess?.Invoke(room);
            },
            (error) => OnCreateFailed?.Invoke(error),
            request,
            true
        );
    }
    
    public Task<List<HttpRoomResponse>> ListAllRooms(CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<List<HttpRoomResponse>>();
        
        if (cancellationToken.IsCancellationRequested)
        {
            tcs.SetCanceled();
            return tcs.Task;
        }
        
        cancellationToken.Register(() => tcs.TrySetCanceled());
        
         _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            createAndListAllEndpointSuffix.URL,
            "GET",
            (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                var rooms = JsonConvert.DeserializeObject<List<HttpRoomResponse>>(dataJson);
                tcs.SetResult(rooms);
            },
            (error) =>
            {
                OnListAllFailed?.Invoke(error);
                tcs.SetException(new System.Exception(error)); 
            },
            null,
            true
        );
         
        return tcs.Task;
    }

    public async void GetRoomDetails(string id)
    {
        await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            $"{getDetailsEndpointSuffix.PrefixUrl}/{id}",
            "GET",
            (response) => OnGetDetailsSuccess?.Invoke(response),
            (error) => OnGetDetailsFailed?.Invoke(error),
            null,
            true
        );
    }
    
    public Task<HttpRoomResponse> JoinRoom(HttpJoinRoomRequest request, string id, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<HttpRoomResponse>();

        if (cancellationToken.IsCancellationRequested)
        {
            tcs.SetCanceled();
            return tcs.Task;
        }
        
        cancellationToken.Register(() => tcs.TrySetCanceled());
        
        _httpApiManager.SendHttpRequest<HttpJoinRoomRequest, HttpRoomResponse>(
            $"{joinEndpointSuffix.PrefixUrl}/{id}{joinEndpointSuffix.SuffixUrl}",
            "POST",
            async (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                HttpRoomResponse room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
                
                await SocketApiManager.Instance.SocketAuthService.ConnectAndSendSocketAuthRequest(
                    PlayerInformationManager.Instance.PlayerAuthInformation.Token,
                    room.Id);
                
                OnJoinSuccess?.Invoke(response);
                tcs.SetResult(response);
            },
            (error) =>
            {
                OnJoinFailed?.Invoke(error);
                tcs.SetException(new System.Exception(error));
            },
            request,
            true
        );
        
        return tcs.Task;
    }

    public async void LeaveRoom(string id)
    {
        await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            $"{leaveEndpointSuffix.PrefixUrl}/{id}{leaveEndpointSuffix.SuffixUrl}",
            "POST",
            (response) =>
            {
                SocketApiManager.Instance.Disconnect();
                OnLeaveSuccess?.Invoke();
            },
            (error) => OnLeaveFailed?.Invoke(error),
            null,
            true
        );
    }

    public async void StartGame(string id)
    {
        await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            $"{startEndpointSuffix.PrefixUrl}/{id}{startEndpointSuffix.SuffixUrl}",
            "POST",
            (response) =>
            {
                SceneEventManager.RequestSceneLoad("Lobby");
            },
            (error) => OnStartFailed?.Invoke(error),
            null,
            true
        );
    }

    public async void ChangeHost(HttpChangeHostRequest request, string id)
    {
        await _httpApiManager.SendHttpRequest<HttpChangeHostRequest, HttpRoomResponse>(
            $"{changeHostEndpointSuffix.PrefixUrl}/{id}{changeHostEndpointSuffix.SuffixUrl}",
            "POST",
            (response) => {},
            (error) => {},
            request,
            true
        );
    }
}
