using UnityEngine;
using System;
public class MinionController : MonoBehaviour
{
    private MovementController _movementController;
    //private EntityActionController _entityActionController;
    private GameObject _target;
    private IDController _idController;


    void Start()
    {
        _movementController = GetComponent<MovementController>();
        //_entityActionController = GetComponent<EntityActionController>();
        _idController = GetComponent<IDController>();
    }

    public void SendAttachRequest(string id)
    {
        SocketAttachRequest request = new SocketAttachRequest
        {
            AttackerID = _idController.ID,
            TargertID = id,
            TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
        };

        SocketApiManager.Instance.SocketActionService.SendAttachRequest(request);
    } 
}
