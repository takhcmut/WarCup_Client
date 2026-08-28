using System;
using DG.Tweening;
using UnityEngine;

public class EntityActionController : MonoBehaviour
{
    protected AnimationController AnimationController;
    private IDController _idController;
    private MovementController _movementController;

    public bool IsInterrupt {get; protected set; }

    protected virtual void Awake()
    {
        AnimationController = GetComponent<AnimationController>();
        
        if (AnimationController == null)
        {
            Debug.LogError("AnimationController component is missing on the GameObject.");
        }

        IsInterrupt = true;
    }
    
    public void OnEnable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketActionService.OnReceiveNormalAttackAnimationResponseSuccess += DoNormalAttackAnimation;
            SocketApiManager.Instance.SocketHpService.OnReceiveHealthUpdate += DoTakeDamageAnimation;
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastSuccess += DoCastSkillAnimation;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLoadModelFinish += GetEntityInformation;
        }
    }

    public void OnDisable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketActionService.OnReceiveNormalAttackAnimationResponseSuccess -= DoNormalAttackAnimation;
            SocketApiManager.Instance.SocketHpService.OnReceiveHealthUpdate -= DoTakeDamageAnimation;   
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastSuccess -= DoCastSkillAnimation;
        }
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLoadModelFinish -= GetEntityInformation;
        }
    }

    private void DoNormalAttackAnimation(SocketNormalAttackAnimationResponse response)
    {
        if (_idController != null && _idController.ID == response.AttackerID)
        {
            NormalAttack(GameManager.Instance.GetGameObject(response.TargetID), response.AttackSpeed);   
        }
    }
    
    private void DoTakeDamageAnimation(SocketHealthResponse response)
    {
        /*if (_idController != null && _idController.ID == response.TargetID)
        {
            AnimationController.TakeDamage();
        }*/
    }

    private void DoCastSkillAnimation(SocketCastSkillResponse response)
    {
        if (_idController != null && _idController.ID == response.AttackerID)
        {
            CastSkill(response);   
        }
    }
    
    protected virtual void CastSkill(SocketCastSkillResponse response)
    {
        if (_movementController != null)
        {
            _movementController.InterpolationSequence?.Kill();
            AnimationController.StopWalking();
        }
        AnimationController.SpecialAttack(response.SkillLength);
        AnimationController.gameObject.transform.LookAt(new Vector3(response.XMousePos, 0, response.ZMousePos));
    }
    
    protected virtual void NormalAttack(GameObject target, float animationSpeed)
    {
        AnimationController.gameObject.transform.LookAt(target.transform);
        AnimationController.SetAttackSpeed(animationSpeed);
        AnimationController.Attack();
    }

    private void GetEntityInformation()
    {
        _idController = GetComponent<IDController>();
        _movementController = GetComponent<MovementController>();
    }
}