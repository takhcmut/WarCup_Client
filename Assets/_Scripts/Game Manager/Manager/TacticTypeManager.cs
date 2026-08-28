using System;
using UnityEngine;

public class TacticTypeManager : MonoBehaviour
{
    private Animator _animator;
    public TacticType TacticType { get; set; }

    void Start()
    {
        _animator = GetComponent<Animator>();
        TacticType = TacticType.Attack;
    }

    public void ChangeTacticType()
    {
        if (TacticType == TacticType.Attack)
        {
            TacticType = TacticType.Defense;
            _animator.SetBool("IsAttack", false);
            PlayerInformationManager.Instance.InGameInformationManager.IsAttack = false;
        }
        else
        {
            TacticType = TacticType.Attack;
            _animator.SetBool("IsAttack", true);
            PlayerInformationManager.Instance.InGameInformationManager.IsAttack = true;
        }
    }
}