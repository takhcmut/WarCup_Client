using System.Collections;
using UnityEngine;

public class KnightActionController : MeleeActionController
{
    private KnightChampionInfo _knightChampionInfo;
    private Coroutine _afterImageCoroutine;
    [SerializeField] private ShadowController[] _afterImageEffect;

    protected override void Awake()
    {
        base.Awake();
        _knightChampionInfo = (KnightChampionInfo) MeleeChampionInfo;
    }
    
    //protected override void CastSkill(SocketCastSkillResponse response)
    //{
    //    base.CastSkill(response);
    //    Vector3 targetPosition = new Vector3(response.NewXPos, 0, response.NewZPos);
    //    if (_afterImageCoroutine == null) _afterImageCoroutine = StartCoroutine(Dash(targetPosition));
    //}
    private IEnumerator Dash(Vector3 newPos)
    {
        while (transform.position != newPos)
        {
            float distance = _knightChampionInfo.ChargeDistance * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, newPos, distance);
            yield return null;
        }
        _afterImageCoroutine = null;
    }
    protected override void CastSkill(SocketCastSkillResponse response)
    {
        base.CastSkill(response);

        Vector3 startPosition = AnimationController.gameObject.transform.position;

        Vector3 newPosition = new Vector3(response.NewXPos, 0, response.NewZPos);
        AnimationController.gameObject.transform.position = newPosition;

        float distance = Vector3.Distance(startPosition, newPosition);

        Vector3 direction = (newPosition - startPosition).normalized;
        Vector3 firstSpawnPosition = startPosition + direction * (distance * 0.25f);
        Vector3 secondSpawnPosition = startPosition + direction * (distance * 0.5f);
        Vector3 thirdSpawnPosition = startPosition + direction * (distance * 0.75f);

        if (distance > 0)
        {
            SpawnShadow(firstSpawnPosition, 0);
        }

        if (distance >= 5f)
        {
            SpawnShadow(secondSpawnPosition, 1);
        }

        if (distance >= 7.5f)
        {
            SpawnShadow(thirdSpawnPosition, 2);
        }
    }

    private void SpawnShadow(Vector3 position, int index)
    {
        if( _afterImageEffect != null)
        {
            ShadowController newShadow = Instantiate(_afterImageEffect[index], position, Quaternion.identity);

            Destroy(newShadow, 1f);
        }
    }
}
