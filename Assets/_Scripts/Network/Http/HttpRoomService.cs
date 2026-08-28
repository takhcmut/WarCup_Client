using System;
using System.Collections.Generic;
using System.Reflection;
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
    
    public event Action<string> OnCreateFailed;
    public event Action OnListAllSuccess;
    public event Action<string> OnListAllFailed;
    public event Action<HttpRoomResponse> OnGetDetailsSuccess;
    public event Action<string> OnGetDetailsFailed;
    public event Action<string> OnJoinFailed;
    public event Action OnLeaveSuccess;
    public event Action<string> OnLeaveFailed;
    public event Action<string> OnChangeHostFailed;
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
            (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                HttpRoomResponse room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
                
                SocketApiManager.Instance.SocketAuthService.ConnectAndSendSocketAuthRequest(
                    PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Token,
                    room.Id);
            },
            (error) => OnCreateFailed?.Invoke(error),
            request,
            true
        );
    }
    
    public async Task<List<HttpRoomResponse>> ListAllRooms(CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<List<HttpRoomResponse>>();
        
        if (cancellationToken.IsCancellationRequested)
        {
            tcs.SetCanceled();
            return await tcs.Task;
        }
        
        cancellationToken.Register(() => tcs.TrySetCanceled());
        
         await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            createAndListAllEndpointSuffix.URL,
            "GET",
            (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                var rooms = JsonConvert.DeserializeObject<List<HttpRoomResponse>>(dataJson);
                
                OnListAllSuccess?.Invoke();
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
         
        return await tcs.Task;
    }

    public async void GetRoomDetails(string id)
    {
        var tcs = new TaskCompletionSource<HttpRoomResponse>();
        
        await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            $"{getDetailsEndpointSuffix.PrefixUrl}/{id}",
            "GET",
            (response) => OnGetDetailsSuccess?.Invoke(response),
            (error) => OnGetDetailsFailed?.Invoke(error),
            null,
            true
        );
    }
    
    public async Task JoinRoom(HttpJoinRoomRequest request, string id, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<HttpRoomResponse>();

        if (cancellationToken.IsCancellationRequested)
        {
            tcs.SetCanceled();
            return;
        }
        
        cancellationToken.Register(() => tcs.TrySetCanceled());
        
        await _httpApiManager.SendHttpRequest<HttpJoinRoomRequest, HttpRoomResponse>(
            $"{joinEndpointSuffix.PrefixUrl}/{id}{joinEndpointSuffix.SuffixUrl}",
            "POST",
            (response) =>
            {
                string dataJson = JsonConvert.SerializeObject(response.Data);
                HttpRoomResponse room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
                
                SocketApiManager.Instance.SocketAuthService.ConnectAndSendSocketAuthRequest(
                    PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Token,
                    room.Id);
                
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
    }

    public async void LeaveRoom(string id)
    {
        await _httpApiManager.SendHttpRequest<object, HttpRoomResponse>(
            $"{leaveEndpointSuffix.PrefixUrl}/{id}{leaveEndpointSuffix.SuffixUrl}",
            "POST",
            (response) =>
            {
                Debug.Log("Leave room failed");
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
            (response) => {},
            (error) =>  OnStartFailed?.Invoke(error),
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
            (error) => OnChangeHostFailed?.Invoke(error),
            request,
            true
        );
    }
}
