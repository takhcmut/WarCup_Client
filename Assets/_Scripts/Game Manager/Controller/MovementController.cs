using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public class MovementController : MonoBehaviour
{ 
    private Sequence _predictionSequence;
    private Sequence _interpolationSequence;
    
    //Animator attribute
    private AnimationController _animator;
    
    public bool IsAttach { get; set; }

    public bool IsPredicting { get; set; }
    public Sequence PredictionSequence => _predictionSequence;
    public Sequence InterpolationSequence => _interpolationSequence;
    
    void Start()
    {   
        _animator = GetComponent<AnimationController>();
    }
    
    void OnEnable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketPositionService.OnReceivePositionSuccess += SyncPositionSuccess;
        }
    }

    void OnDisable()
    {
        _predictionSequence?.Kill();
        _interpolationSequence?.Kill();
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketPositionService.OnReceivePositionSuccess -= SyncPositionSuccess; 
        }
    }

    private void SyncPositionSuccess(SocketPositionResponse response)
    {
        foreach (var obj in response.Objects)
        {
            GameObject gameObject = GameManager.Instance.GetGameObject(obj.ID);
            if (gameObject == null) continue;

            MovementController movementController = gameObject.GetComponent<MovementController>();
            if (movementController == null) continue;
            
            if (obj.ID != PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
            {
                movementController.StartInterpolating(new Vector3(obj.TargetX, 0, obj.TargetZ), obj.Speed);
            }
            else
            {
                if (!IsAttach)
                {
                    if (IsPredicting)
                    {
                        var authoritativePosition = new Vector3(obj.TargetX, 0, obj.TargetZ);
                        movementController.Reconcile(authoritativePosition);
                    }
                    else
                    {
                        var authoritativePosition = new Vector3(obj.TargetX, 0, obj.TargetZ);
                        float error = Vector3.Distance(gameObject.transform.position, authoritativePosition);
                        
                        if (error > PlayerInformationManager.Instance.InGameInformationManager.ChampionSpeed)
                        {
                            movementController.StartInterpolating(new Vector3(obj.TargetX, 0, obj.TargetZ), obj.Speed);
                        }
                    }
                }
                else
                {
                    movementController.StartInterpolating(new Vector3(obj.TargetX, 0, obj.TargetZ), obj.Speed);
                }
            }
        }
    }

    private void StartInterpolating(Vector3 targetPosition, float speed)
    {
        if (IsPredicting) return;
        _interpolationSequence?.Kill();
        
        float duration = Vector3.Distance(transform.position, targetPosition) / speed;
        if (duration <= 0) return;

        _interpolationSequence = DOTween.Sequence();
        _interpolationSequence.Append(transform.DOMove(targetPosition, duration).SetEase(Ease.Linear))
            .Join(transform.DOLookAt(targetPosition, 0.25f))
            .OnStart(() => _animator.StartWalking())
            .OnComplete(() => _animator.StopWalking());
    }
    
    private void Reconcile(Vector3 authoritativeCurrentPosition)
    {
        transform.position = new Vector3(transform.position.x, 0, transform.position.z);
        float error = Vector3.Distance(transform.position, authoritativeCurrentPosition);

        if (error >  PlayerInformationManager.Instance.InGameInformationManager.ChampionSpeed * 2)
        {
            Debug.LogWarning($"Hiệu chỉnh vị trí do sai số dự đoán: {error}m");
            
            _predictionSequence?.Kill();
            _animator.StopWalking();
            IsPredicting = false;
            
            transform.rotation = Quaternion.LookRotation((authoritativeCurrentPosition - transform.position).normalized);
            transform.position = authoritativeCurrentPosition;
        }
    }
    
    public void ExecutePredictedMove(List<Vector3> worldPath)
    {
        if (worldPath == null || worldPath.Count == 0) return;

        if (!IsPredicting)
        {
            _animator.StartWalking();
        }
        
        _predictionSequence?.Kill();
        IsPredicting = true;
        
        _predictionSequence = DOTween.Sequence();

        Vector3 lastPosition = transform.position;
        for (int i = 0; i < worldPath.Count; i++)
        {
            float distance = Vector3.Distance(lastPosition, worldPath[i]);
            float duration = distance / PlayerInformationManager.Instance.InGameInformationManager.ChampionSpeed;
            
            _predictionSequence.Append(transform.DOMove(worldPath[i], duration).SetEase(Ease.Linear));
            _predictionSequence.Join(transform.DOLookAt(worldPath[i], 0.25f));   
            
            lastPosition = worldPath[i];
        }
        
        _predictionSequence.OnComplete(() =>
        {
            _animator.StopWalking();
            IsPredicting = false;
        });
    }
}