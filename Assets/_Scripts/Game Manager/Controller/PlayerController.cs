using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private MovementController _movementController;
    private AnimationController _animator;
    private EntityActionController _entityActionController;
    
    void Start()
    {
        _movementController = GetComponent<MovementController>();
        _animator = GetComponent<AnimationController>();
        _entityActionController = GetComponent<EntityActionController>();
    }

    void OnEnable()
    {        
        if (MouseManager.Instance != null)
        {
            MouseManager.Instance.OnRightClick += HandleMoveInput;
            MouseManager.Instance.OnRayCastHit += HandleAttachInput;
        }
    }

    void OnDisable()
    {
        if (MouseManager.Instance != null)
        {
            MouseManager.Instance.OnRightClick -= HandleMoveInput;
            MouseManager.Instance.OnRayCastHit -= HandleAttachInput;
        }
    }
    
    void Update()
    {   
        if (Input.GetKeyDown(KeyCode.E))
        {       
            SendCastSkillRequest();

            if (_entityActionController.IsInterrupt && !GameManager.Instance.IsOnCooldown)
            {
                _movementController.PredictionSequence?.Kill();
                _animator.StopWalking();
                _movementController.IsPredicting = false;   
            }
        }
        
        SpawnMinion();
    }
    
    private void HandleMoveInput(Vector3 worldTarget)
    {
        _movementController.IsAttach = false;
        SendMoveRequest(worldTarget);
        PredictAndMoveLocally(worldTarget);
    }

    private void HandleAttachInput(string id)
    {
        if (id != PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
        {
            _movementController.PredictionSequence?.Kill();
            _animator.StopWalking();
            _movementController.IsPredicting = false;   
        }
        
        _movementController.IsAttach = true;
        SendAttachRequest(id);
    }
    
    private void SendCastSkillRequest()
    {
        Vector3 targetPosition;
        bool hasValidTarget = MouseManager.Instance.GetMouseWorldPosition(out targetPosition);
        
        if (hasValidTarget)
        {
            var request = new SocketCastSkillRequest
            {
                AttackerID = PlayerInformationManager.Instance.InGameInformationManager.PlayerID,
                XPos = targetPosition.x,
                ZPos = targetPosition.z,
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
            
            SocketApiManager.Instance.SocketActionService.SendCastSkillRequest(request);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy vị trí hợp lệ trên mặt đất.");
        }
    }

    private void SendAttachRequest(string id)
    {   
        SocketAttachRequest request = new SocketAttachRequest
        {
            AttackerID = PlayerInformationManager.Instance.InGameInformationManager.PlayerID,
            TargertID = id,
            TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };
            
        SocketApiManager.Instance.SocketActionService.SendAttachRequest(request);
    }
    
    private void SendMoveRequest(Vector3 target)
    {
        var request = new SocketPositionRequest
        {
            ID = PlayerInformationManager.Instance.InGameInformationManager.PlayerID,
            PosX = target.x,
            PosZ = target.z,
            TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        SocketApiManager.Instance.SocketPositionService.SendPositionRequest(request);
    }
    
    private void PredictAndMoveLocally(Vector3 targetPos)
    {
        var converter = GameManager.Instance.Converter;
        var walkableGrid = GameManager.Instance.WalkableGrid;

        if (converter == null || walkableGrid == null)
        {
            Debug.LogError("Converter hoặc WalkableGrid chưa sẵn sàng!");
            return;
        }

        Vector2Int startGridPos = converter.WorldPositionToGridIndex(transform.position);
        Vector2Int endGridPos = converter.WorldPositionToGridIndex(targetPos);
        List<Vector2Int> gridPath = ThetaStarPathfinder.FindPath(walkableGrid, startGridPos, endGridPos);
        
        if (gridPath != null && gridPath.Count > 1)
        { 
            List<Vector3> worldPath = new List<Vector3>();  
            for (int i = 1; i < gridPath.Count; i++)
            {
                worldPath.Add(converter.GridIndexToWorldPosition(gridPath[i]));
            }

            _movementController.ExecutePredictedMove(worldPath);
        }
    }
    
    private void SpawnMinion()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SocketSpawningMinionRequest request = CreateSpawningMinionRequest(0);
            SocketApiManager.Instance.SocketMinionService.SendSpawningMinionRequest(request);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SocketSpawningMinionRequest request = CreateSpawningMinionRequest(1);
            SocketApiManager.Instance.SocketMinionService.SendSpawningMinionRequest(request);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SocketSpawningMinionRequest request = CreateSpawningMinionRequest(2);
            SocketApiManager.Instance.SocketMinionService.SendSpawningMinionRequest(request);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SocketSpawningMinionRequest request = CreateSpawningMinionRequest(3);
            SocketApiManager.Instance.SocketMinionService.SendSpawningMinionRequest(request);
        }
    }

    private SocketSpawningMinionRequest CreateSpawningMinionRequest(short minionType)
    {
        SocketSpawningMinionRequest request = new SocketSpawningMinionRequest()
        {
            MinionType = minionType,
            OwnerSlot = PlayerInformationManager.Instance.InGameInformationManager.PlayerSlot,
            IsAttack = PlayerInformationManager.Instance.InGameInformationManager.IsAttack,
            TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
        };
        
        return request;
    }
}
