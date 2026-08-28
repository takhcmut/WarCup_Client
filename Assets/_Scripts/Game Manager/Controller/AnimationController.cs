using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class AnimationController : MonoBehaviour
{
    private Animator _animator;
    
    private void Start()
    {
        _animator = GetComponent<Animator>();
    }
    
    public void StartWalking()
    {
        _animator?.SetBool("Walking", true);
    }

    public void StopWalking()
    {
        _animator?.SetBool("Walking", false);
    }

    public void Attack()
    {
        _animator?.SetTrigger("Attack");
    }
    
    public void SpecialAttack(float duration)
    {
        StartCoroutine(TriggerSpecialAttack(duration));
    }
    
    public void TakeDamage()
    {
        _animator?.SetTrigger("Hit");
    }
    public void Intro()
    {
        _animator?.SetTrigger("Intro");
    }
    
    public void SetAttackSpeed(float speed)
    {
        _animator?.SetFloat("AttackSpeed", speed);
    }
    
    public void SetMovingSpeed(float speed)
    {
        _animator?.SetFloat("MovingSpeed", speed);
    }
    public void Die()
    {
        _animator?.SetTrigger("Die");
        _animator?.SetBool("Dead", true);
    }
    public void Respawn()
    {
        _animator?.SetBool("Dead", false);
    }
    public void Die(float duration)
    {
        StartCoroutine(TriggerDie(duration));
    }
    public IEnumerator TriggerSpecialAttack(float duration)
    {
        _animator?.SetTrigger("SpecialAttack");
        if (duration > 0)
        {
            _animator?.SetBool("SpecialAttacking", true);
            yield return new WaitForSeconds(duration);
            _animator?.SetBool("SpecialAttacking", false);
        }
        else
        {
            yield return null;
        }
    }
    public IEnumerator TriggerDie(float duration)
    {
        _animator?.SetTrigger("Die");
        if (duration > 0)
        {
            _animator?.SetBool("Dead", true);
            yield return new WaitForSeconds(duration);
            _animator?.SetBool("Dead", false);
        }
        else
        {
            yield return null;
        }
    }
}
