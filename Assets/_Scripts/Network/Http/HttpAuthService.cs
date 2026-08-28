using System;
using UnityEngine;
using Newtonsoft.Json;
using System.Threading;
using System.Threading.Tasks;

public class HttpAuthService : MonoBehaviour
{
    [SerializeField] private StaticURL loginEndpointSuffix;
    [SerializeField] private StaticURL registerEndpointSuffix;
    [SerializeField] private StaticURL logoutEndpointSuffix;


    private HttpApiManager _httpApiManager;

    public event Action<HttpAuthHttpResponse> OnLoginSuccess;
    public event Action<string> OnLoginFailed;
    public event Action<string> OnRegisterSuccess;
    public event Action<string> OnRegisterFailed;

    void Awake()
    {
        _httpApiManager = GetComponent<HttpApiManager>();
    }

    public async void Login(HttpAuthRequest request)
    {
        await _httpApiManager.SendHttpRequest<HttpAuthRequest, HttpAuthHttpResponse>(
            loginEndpointSuffix.URL,
            "POST",
            (response) =>
            {
                OnLoginSuccess?.Invoke(response);
                SceneEventManager.RequestSceneLoad("Homepage");
            },
            (error) =>
            {
                OnLoginFailed?.Invoke(error);
            },
            request,
            false
        );
    }

    public async void Register(HttpAuthRequest request)
    {
        await _httpApiManager.SendHttpRequest<HttpAuthRequest, HttpAuthHttpResponse>(
            registerEndpointSuffix.URL,
            "POST",
            (response) => OnRegisterSuccess?.Invoke(response.Message),
            (error) => OnRegisterFailed?.Invoke(error),
            request,
            false
        );
    }
    
    public async Task LogOut(HttpLogOutRequest request)
    {
        await _httpApiManager.SendHttpRequest<HttpLogOutRequest, HttpResponse>(
            logoutEndpointSuffix.URL,
            "POST",
            (response) =>
            {
                Debug.Log("Logout successful");
                PlayerInformationManager.Instance.AuthInformationManager.ClearPlayerAuthInformation();
            },
            (error) =>
            {
                Debug.LogError($"Logout failed: {error}");
            },
            request,
            true
        );
    }
}
