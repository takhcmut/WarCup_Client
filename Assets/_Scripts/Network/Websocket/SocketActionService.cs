using System;
using UnityEngine;

public class SocketActionService : MonoBehaviour
{
    private SocketApiManager _socketApiManager;

    //Normal attack
    public event Action<string> OnSendAttachRequestFailed;

    // Skill cast
    public event Action<SocketCastSkillResponse> OnReceiveSkillCastSuccess;
    public event Action<string> OnReceiveSkillCastFailed;
    public event Action<string> OnSendSkillCastFailed;

    //Normal attack animation broadcast
    public event Action<SocketNormalAttackAnimationResponse> OnReceiveNormalAttackAnimationResponseSuccess;
    public event Action<string> OnReceiveNormalAttackAnimationResponseFailed;


    void Awake()
    {
        _socketApiManager = GetComponent<SocketApiManager>();
    }

    void OnEnable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.RegisterMessageHandler(MessageType.NormalAttackAnimationResponse, ReceiveNormalAttackAnimationResponse);
            _socketApiManager.RegisterMessageHandler(MessageType.CastSkillResponse, ReceiveCastSkillResponse);
        }
    }

    void OnDisable()
    {
        if (_socketApiManager != null)
        {
            _socketApiManager.UnregisterMessageHandler(MessageType.NormalAttackAnimationResponse, ReceiveNormalAttackAnimationResponse);
            _socketApiManager.UnregisterMessageHandler(MessageType.CastSkillResponse, ReceiveCastSkillResponse);
        }
    }

    private void ReceiveCastSkillResponse(short messageType, byte[] messageData)
    {
        try
        {
            var response = SocketCastSkillResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceiveSkillCastFailed?.Invoke("Deserialize skill cast failed");
                return;
            }

            OnReceiveSkillCastSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceiveSkillCastFailed?.Invoke($"Receive skill cast error: {e.Message}");
        }
    }

    private void ReceiveNormalAttackAnimationResponse(short messageType, byte[] messageData)
    {
        try
        {
            var response = SocketNormalAttackAnimationResponse.Deserialize(messageData);
            if (response == null)
            {
                OnReceiveNormalAttackAnimationResponseFailed?.Invoke("Deserialize normal attack animation broadcast failed");
                return;
            }

            OnReceiveNormalAttackAnimationResponseSuccess?.Invoke(response);
        }
        catch (Exception e)
        {
            OnReceiveNormalAttackAnimationResponseFailed?.Invoke($"Receive normal attack animation error: {e.Message}");
        }
    }

    public async void SendAttachRequest(SocketAttachRequest request)
    {
        if (_socketApiManager == null || !_socketApiManager.IsConnected)
        {
            OnSendAttachRequestFailed?.Invoke("Socket not connected or not available for sending attack request.");
            return;
        }

        try
        {
            byte[] data = SocketAttachRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.NormalAttackRequest, data);
        }
        catch (Exception e)
        {
            OnSendAttachRequestFailed?.Invoke($"Send normal attack request error: {e.Message}");
        }
    }

    public async void SendCastSkillRequest(SocketCastSkillRequest request)
    {
        if (_socketApiManager== null || !_socketApiManager.IsConnected)
        {
            OnSendSkillCastFailed?.Invoke("Socket not connected or not available for sending skill cast request.");
            return;
        }

        try
        {
            byte[] data = SocketCastSkillRequest.Serialize(request);
            await _socketApiManager.SendMessage(MessageType.CastSkillRequest, data);
        }
        catch (Exception e)
        {
            OnSendSkillCastFailed?.Invoke($"Send skill cast request error: {e.Message}");
        }
    }
}
